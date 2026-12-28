using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace AI2P.Connectors;

/// <summary>
/// ЗАГРУЗКА КОМПЬЮТЕРА СЕРВЕРА (T-999-S0, инструмент агента get_machine_load, действие
/// справочника AI2P.System.Load): процессор, оперативная память, файл подкачки, видеокарты —
/// загрузка по движкам (3D, Cuda, Copy, VideoDecode/Encode, Compute…) и видеопамять.
///
/// Ответ — JSON, а не текст на языке: числа агенту нужны как числа, а подписи полей не
/// надо переводить на пять языков. Объёмы — в МБ, загрузка — в процентах.
///
/// Источники на Windows: счётчики производительности PDH (два замера с паузой — процент
/// бывает только «за интервал»): \Processor(_Total)\% Processor Time,
/// \GPU Engine(*)\Utilization Percentage (то же, что вкладка «Производительность» диспетчера
/// задач: сумма процессов по движку, по типу движка — максимум), \GPU Adapter Memory(*)\
/// Dedicated/Shared Usage; GlobalMemoryStatusEx (память и предел выделения);
/// NtQuerySystemInformation(SystemPageFileInformation) — размер и занятость каждого файла
/// подкачки. Объём видеопамяти и загрузку NVIDIA дополнительно даёт nvidia-smi, если он есть.
/// На Linux — /proc/stat, /proc/meminfo (swap) и nvidia-smi. Любой недоступный источник не
/// роняет ответ: в нём появляется поле errors.
/// </summary>
public static class MachineLoad
{
    /// <summary>Снять загрузку. sampleMs — интервал между двумя замерами процентов.</summary>
    public static string Collect(int sampleMs = 1000)
    {
        sampleMs = Math.Clamp(sampleMs, 200, 5000);
        var root = new JsonObject
        {
            ["machine"] = Environment.MachineName,
            ["time"] = DateTimeOffset.Now.ToString("yyyy-MM-ddTHH:mm:sszzz", CultureInfo.InvariantCulture),
            ["os"] = RuntimeInformation.OSDescription,
            ["logicalCpus"] = Environment.ProcessorCount,
            ["sampleMs"] = sampleMs,
        };
        var errors = new JsonArray();
        try
        {
            if (OperatingSystem.IsWindows()) CollectWindows(root, errors, sampleMs);
            else if (OperatingSystem.IsLinux()) CollectLinux(root, errors, sampleMs);
            else errors.Add("cpu/memory: unsupported OS");
        }
        catch (Exception ex) { errors.Add("collect: " + ex.Message); }

        try { CollectNvidiaSmi(root); }
        catch (Exception ex) { errors.Add("nvidia-smi: " + ex.Message); }

        if (errors.Count > 0) root["errors"] = errors;
        return root.ToJsonString(new JsonSerializerOptions { WriteIndented = true });
    }

    private static double R1(double v) => Math.Round(v, 1);
    private static long Mb(ulong bytes) => (long)(bytes / (1024 * 1024));

    // ------------------------------------------------------------------ Windows

    private static void CollectWindows(JsonObject root, JsonArray errors, int sampleMs)
    {
        // память и предел выделения (commit): «файл подкачки» у GlobalMemoryStatusEx — это
        // ОЗУ + все файлы подкачки, поэтому сами файлы считаем отдельно ниже
        var ms = new MEMORYSTATUSEX { dwLength = (uint)Marshal.SizeOf<MEMORYSTATUSEX>() };
        if (GlobalMemoryStatusEx(ref ms))
        {
            root["memory"] = new JsonObject
            {
                ["totalMb"] = Mb(ms.ullTotalPhys),
                ["usedMb"] = Mb(ms.ullTotalPhys - ms.ullAvailPhys),
                ["freeMb"] = Mb(ms.ullAvailPhys),
                ["loadPercent"] = ms.dwMemoryLoad,
            };
            root["commit"] = new JsonObject
            {
                ["limitMb"] = Mb(ms.ullTotalPageFile),
                ["usedMb"] = Mb(ms.ullTotalPageFile - ms.ullAvailPageFile),
                ["freeMb"] = Mb(ms.ullAvailPageFile),
            };
        }
        else errors.Add("GlobalMemoryStatusEx failed");

        try { root["pageFile"] = PageFiles(); }
        catch (Exception ex) { errors.Add("pagefile: " + ex.Message); }

        // проценты: два замера одного запроса PDH
        if (PdhOpenQueryW(null, IntPtr.Zero, out var q) != 0) { errors.Add("PdhOpenQuery failed"); return; }
        try
        {
            PdhAddEnglishCounterW(q, @"\Processor(_Total)\% Processor Time", IntPtr.Zero, out var cpu);
            var gpuEngOk = PdhAddEnglishCounterW(q, @"\GPU Engine(*)\Utilization Percentage", IntPtr.Zero, out var gpuEng) == 0;
            var dedOk = PdhAddEnglishCounterW(q, @"\GPU Adapter Memory(*)\Dedicated Usage", IntPtr.Zero, out var ded) == 0;
            var shOk = PdhAddEnglishCounterW(q, @"\GPU Adapter Memory(*)\Shared Usage", IntPtr.Zero, out var sh) == 0;
            PdhCollectQueryData(q);
            Thread.Sleep(sampleMs);
            PdhCollectQueryData(q);

            var cpuVals = ReadArray(cpu);
            if (cpuVals.Count > 0)
                root["cpu"] = new JsonObject { ["loadPercent"] = R1(cpuVals.Values.First()) };
            else errors.Add("cpu counter: no data");

            // адаптер = часть имени «luid_0x…_0x…»; движок = phys_N_eng_M; тип — после engtype_
            var adapters = new SortedDictionary<string, JsonObject>(StringComparer.Ordinal);
            JsonObject Adapter(string luid) =>
                adapters.TryGetValue(luid, out var a) ? a : adapters[luid] = new JsonObject { ["luid"] = luid };

            if (gpuEngOk)
            {
                var byEngine = new Dictionary<(string Luid, string Eng, string Type), double>();
                foreach (var (name, v) in ReadArray(gpuEng))
                {
                    var luid = Part(name, "luid_", "_phys_");
                    var eng = Part(name, "_phys_", "_engtype_");
                    var ti = name.IndexOf("_engtype_", StringComparison.Ordinal);
                    if (luid is null || eng is null || ti < 0) continue;
                    var type = name[(ti + 9)..];
                    if (type.Length == 0) type = "Other";
                    var key = (luid, eng, type);
                    byEngine[key] = byEngine.GetValueOrDefault(key) + v;
                }
                foreach (var g in byEngine.GroupBy(k => k.Key.Luid))
                {
                    var engines = new JsonObject();
                    foreach (var t in g.GroupBy(k => k.Key.Type).OrderBy(t => t.Key, StringComparer.OrdinalIgnoreCase))
                        engines[t.Key] = R1(Math.Min(100, t.Max(x => x.Value)));
                    var a = Adapter(g.Key);
                    a["loadPercent"] = R1(Math.Min(100, g.Max(x => x.Value)));
                    a["engines"] = engines;
                }
            }
            else errors.Add("GPU Engine counters unavailable");

            void Mem(bool ok, IntPtr c, string field)
            {
                if (!ok) return;
                foreach (var (name, v) in ReadArray(c))
                {
                    var luid = Part(name, "luid_", "_phys_");
                    if (luid is null) continue;
                    var a = Adapter(luid);
                    a[field] = (long)(v / (1024 * 1024));
                }
            }
            Mem(dedOk, ded, "dedicatedUsedMb");
            Mem(shOk, sh, "sharedUsedMb");

            // адаптеры без нагрузки и без памяти (программный рендер Microsoft) — шум
            var list = new JsonArray();
            foreach (var a in adapters.Values)
                if (a.ContainsKey("engines") || (a["dedicatedUsedMb"]?.GetValue<long>() ?? 0) > 0)
                    list.Add(a);
            root["gpuAdapters"] = list;
        }
        finally { PdhCloseQuery(q); }
    }

    private static string? Part(string s, string from, string to)
    {
        var i = s.IndexOf(from, StringComparison.Ordinal);
        if (i < 0) return null;
        i += from.Length;
        var j = s.IndexOf(to, i, StringComparison.Ordinal);
        return j < 0 ? s[i..] : s[i..j];
    }

    private static Dictionary<string, double> ReadArray(IntPtr counter)
    {
        var result = new Dictionary<string, double>(StringComparer.Ordinal);
        uint size = 0;
        var st = PdhGetFormattedCounterArrayW(counter, PDH_FMT_DOUBLE | PDH_FMT_NOCAP100, ref size, out var count, IntPtr.Zero);
        if (st != PDH_MORE_DATA || size == 0) return result;
        var buf = Marshal.AllocHGlobal((int)size);
        try
        {
            if (PdhGetFormattedCounterArrayW(counter, PDH_FMT_DOUBLE | PDH_FMT_NOCAP100, ref size, out count, buf) != 0)
                return result;
            // PDH_FMT_COUNTERVALUE_ITEM_W: szName (указатель), CStatus (uint) + выравнивание,
            // double — на x64 и x86 значение лежит со смещением 16, размер записи 24
            for (var i = 0; i < count; i++)
            {
                var item = buf + i * 24;
                var name = Marshal.PtrToStringUni(Marshal.ReadIntPtr(item)) ?? "";
                var status = (uint)Marshal.ReadInt32(item + 8);
                if (status > 1) continue; // PDH_CSTATUS_VALID_DATA = 0, NEW_DATA = 1
                var v = BitConverter.Int64BitsToDouble(Marshal.ReadInt64(item + 16));
                result[name] = result.GetValueOrDefault(name) + v;
            }
        }
        finally { Marshal.FreeHGlobal(buf); }
        return result;
    }

    private static JsonObject PageFiles()
    {
        var page = (ulong)Environment.SystemPageSize;
        var size = 4096;
        for (var attempt = 0; attempt < 6; attempt++)
        {
            var buf = Marshal.AllocHGlobal(size);
            try
            {
                var st = NtQuerySystemInformation(18 /* SystemPageFileInformation */, buf, size, out var ret);
                if (st == unchecked((int)0xC0000004)) { size = Math.Max(size * 2, ret); continue; }
                if (st != 0) throw new InvalidOperationException($"NtQuerySystemInformation 0x{st:X8}");
                var files = new JsonArray();
                ulong total = 0, used = 0, peak = 0;
                if (ret > 0)
                {
                    var off = 0;
                    while (true)
                    {
                        var p = buf + off;
                        var next = Marshal.ReadInt32(p);
                        var t = (ulong)(uint)Marshal.ReadInt32(p + 4) * page;
                        var u = (ulong)(uint)Marshal.ReadInt32(p + 8) * page;
                        var pk = (ulong)(uint)Marshal.ReadInt32(p + 12) * page;
                        var len = (ushort)Marshal.ReadInt16(p + 16);
                        var namePtr = Marshal.ReadIntPtr(p + (IntPtr.Size == 8 ? 24 : 20));
                        var name = namePtr == IntPtr.Zero ? "" : Marshal.PtrToStringUni(namePtr, len / 2);
                        if (name.StartsWith(@"\??\", StringComparison.Ordinal)) name = name[4..];
                        files.Add(new JsonObject
                        {
                            ["path"] = name,
                            ["totalMb"] = Mb(t),
                            ["usedMb"] = Mb(u),
                            ["freeMb"] = Mb(t - Math.Min(t, u)),
                            ["peakMb"] = Mb(pk),
                        });
                        total += t; used += u; peak += pk;
                        if (next == 0) break;
                        off += next;
                    }
                }
                return new JsonObject
                {
                    ["totalMb"] = Mb(total),
                    ["usedMb"] = Mb(used),
                    ["freeMb"] = Mb(total - Math.Min(total, used)),
                    ["peakMb"] = Mb(peak),
                    ["files"] = files,
                };
            }
            finally { Marshal.FreeHGlobal(buf); }
        }
        throw new InvalidOperationException("buffer too small");
    }

    // ------------------------------------------------------------------ Linux

    private static void CollectLinux(JsonObject root, JsonArray errors, int sampleMs)
    {
        try
        {
            static (ulong Idle, ulong Total) Stat()
            {
                var f = File.ReadLines("/proc/stat").First().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var v = f.Skip(1).Select(ulong.Parse).ToArray();
                var idle = v[3] + (v.Length > 4 ? v[4] : 0);
                return (idle, (ulong)v.Sum(x => (decimal)x));
            }
            var a = Stat();
            Thread.Sleep(sampleMs);
            var b = Stat();
            var dt = b.Total - a.Total;
            root["cpu"] = new JsonObject
            {
                ["loadPercent"] = dt == 0 ? 0 : R1(100.0 * (dt - (b.Idle - a.Idle)) / dt),
            };
        }
        catch (Exception ex) { errors.Add("cpu: " + ex.Message); }

        try
        {
            var m = File.ReadLines("/proc/meminfo")
                .Select(l => l.Split(':', 2))
                .Where(p => p.Length == 2)
                .ToDictionary(p => p[0].Trim(),
                    p => ulong.TryParse(p[1].Trim().Split(' ')[0], out var kb) ? kb * 1024 : 0);
            ulong G(string k) => m.GetValueOrDefault(k);
            var total = G("MemTotal");
            var avail = m.ContainsKey("MemAvailable") ? G("MemAvailable") : G("MemFree") + G("Cached");
            root["memory"] = new JsonObject
            {
                ["totalMb"] = Mb(total),
                ["usedMb"] = Mb(total - Math.Min(total, avail)),
                ["freeMb"] = Mb(avail),
                ["loadPercent"] = total == 0 ? 0 : R1(100.0 * (total - avail) / total),
            };
            var st = G("SwapTotal");
            var sf = G("SwapFree");
            root["pageFile"] = new JsonObject
            {
                ["totalMb"] = Mb(st),
                ["usedMb"] = Mb(st - Math.Min(st, sf)),
                ["freeMb"] = Mb(sf),
            };
        }
        catch (Exception ex) { errors.Add("memory: " + ex.Message); }
    }

    // ------------------------------------------------------------------ NVIDIA

    private static void CollectNvidiaSmi(JsonObject root)
    {
        var exe = OperatingSystem.IsWindows() ? "nvidia-smi.exe" : "nvidia-smi";
        var found = (Environment.GetEnvironmentVariable("PATH") ?? "")
            .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
            .Select(d => Path.Combine(d.Trim(), exe))
            .FirstOrDefault(p => { try { return File.Exists(p); } catch { return false; } });
        if (found is null && OperatingSystem.IsWindows())
        {
            var sys = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), exe);
            if (File.Exists(sys)) found = sys;
        }
        if (found is null) return; // нет NVIDIA — не ошибка

        var psi = new ProcessStartInfo(found,
            "--query-gpu=index,name,utilization.gpu,utilization.memory,memory.total,memory.used,memory.free,temperature.gpu,power.draw " +
            "--format=csv,noheader,nounits")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };
        using var p = Process.Start(psi) ?? throw new InvalidOperationException("not started");
        var errTask = p.StandardError.ReadToEndAsync();
        var outTask = p.StandardOutput.ReadToEndAsync();
        if (!p.WaitForExit(10_000)) { try { p.Kill(); } catch { } throw new TimeoutException("timeout"); }
        var text = outTask.Result;
        _ = errTask.Result;
        if (p.ExitCode != 0) throw new InvalidOperationException("exit " + p.ExitCode + ": " + text.Trim());

        static JsonNode? Num(string s) =>
            double.TryParse(s.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? JsonValue.Create(v) : null;

        var gpus = new JsonArray();
        foreach (var line in text.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var f = line.Split(',');
            if (f.Length < 9) continue;
            gpus.Add(new JsonObject
            {
                ["index"] = Num(f[0]),
                ["name"] = f[1].Trim(),
                ["loadPercent"] = Num(f[2]),
                ["memoryControllerPercent"] = Num(f[3]),
                ["memoryTotalMb"] = Num(f[4]),
                ["memoryUsedMb"] = Num(f[5]),
                ["memoryFreeMb"] = Num(f[6]),
                ["temperatureC"] = Num(f[7]),
                ["powerW"] = Num(f[8]),
            });
        }
        root["nvidia"] = gpus;
    }

    // ------------------------------------------------------------------ P/Invoke

    private const uint PDH_FMT_DOUBLE = 0x00000200;
    private const uint PDH_FMT_NOCAP100 = 0x00008000;
    private const uint PDH_MORE_DATA = 0x800007D2;

    [StructLayout(LayoutKind.Sequential)]
    private struct MEMORYSTATUSEX
    {
        public uint dwLength;
        public uint dwMemoryLoad;
        public ulong ullTotalPhys;
        public ulong ullAvailPhys;
        public ulong ullTotalPageFile;
        public ulong ullAvailPageFile;
        public ulong ullTotalVirtual;
        public ulong ullAvailVirtual;
        public ulong ullAvailExtendedVirtual;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX buffer);

    [DllImport("ntdll.dll")]
    private static extern int NtQuerySystemInformation(int infoClass, IntPtr info, int length, out int returnLength);

    [DllImport("pdh.dll", CharSet = CharSet.Unicode)]
    private static extern uint PdhOpenQueryW(string? dataSource, IntPtr userData, out IntPtr query);

    [DllImport("pdh.dll", CharSet = CharSet.Unicode)]
    private static extern uint PdhAddEnglishCounterW(IntPtr query, string path, IntPtr userData, out IntPtr counter);

    [DllImport("pdh.dll")]
    private static extern uint PdhCollectQueryData(IntPtr query);

    [DllImport("pdh.dll", CharSet = CharSet.Unicode)]
    private static extern uint PdhGetFormattedCounterArrayW(IntPtr counter, uint format, ref uint bufferSize,
        out uint itemCount, IntPtr itemBuffer);

    [DllImport("pdh.dll")]
    private static extern uint PdhCloseQuery(IntPtr query);
}
