using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using AI2P.Core.Entities;

namespace AI2P.Core;

/// <summary>Один отрезок жизни задачи (T-969-S0): пуск (работа) либо пауза.</summary>
public sealed class TaskRun
{
    /// <summary>Начало отрезка (UTC).</summary>
    public DateTime Start { get; set; }
    /// <summary>Конец отрезка (UTC); null — отрезок идёт сейчас.</summary>
    public DateTime? End { get; set; }
    /// <summary>Плановое время ПУСКА в часах (оценка на момент пуска, либо самооценка агента
    /// в его ходе); у паузы 0.</summary>
    public double PlannedHours { get; set; }
    /// <summary>«work» — работа, «pause» — пауза (<see cref="TaskRuns.Work"/>, <see cref="TaskRuns.Pause"/>).</summary>
    public string Kind { get; set; } = TaskRuns.Work;
    /// <summary>Состояние задачи ДО отрезка (исходный цвет перелива).</summary>
    public string From { get; set; } = "";
    /// <summary>Состояние задачи ПОСЛЕ отрезка (конечный цвет перелива); пусто — идёт.</summary>
    public string To { get; set; } = "";
    /// <summary>Исполнитель отрезка (T-973-S0): id исполнителя на момент его начала; пусто —
    /// отрезок записан до T-973-S0 (тогда исполнителя ищут по заданиям задачи).</summary>
    public string Executor { get; set; } = "";

    public double Hours(DateTime now) => Math.Max(((End ?? now) - Start).TotalHours, 0);
}

/// <summary>
/// ЖУРНАЛ ПУСКОВ ЗАДАЧИ (T-969-S0): по каждому пуску — начало, плановое время, конец и вид
/// «работа/пауза». Хранится в launch_json задачи ключом <see cref="Key"/> (массив), поэтому
/// схема БД не меняется, а журнал реплицируется вместе с задачей.
///
/// <para>Ведётся сменой статуса (<c>TaskService.ChangeStatus</c> и сохранение формы): переход
/// в «в работе» открывает отрезок работы с планом задачи, в «пауза» — отрезок паузы, любой
/// переход закрывает открытый отрезок. Самооценка агента (<c>SetEstimate</c>) правит план
/// открытого отрезка — при повторном пуске оценка своя.</para>
/// </summary>
public static class TaskRuns
{
    public const string Key = "runs";
    public const string Work = "work";
    public const string Pause = "pause";

    /// <summary>Сколько отрезков хранить: старые отбрасываются, чтобы launch_json не рос.</summary>
    public const int Limit = 40;

    public static List<TaskRun> Read(string? launchJson)
    {
        var list = new List<TaskRun>();
        if (string.IsNullOrWhiteSpace(launchJson))
        {
            return list;
        }
        try
        {
            using var doc = JsonDocument.Parse(launchJson);
            if (doc.RootElement.ValueKind != JsonValueKind.Object
                || !doc.RootElement.TryGetProperty(Key, out var arr) || arr.ValueKind != JsonValueKind.Array)
            {
                return list;
            }
            foreach (var e in arr.EnumerateArray())
            {
                if (e.ValueKind != JsonValueKind.Object || Dt(e, "s") is not { } start)
                {
                    continue;
                }
                list.Add(new TaskRun
                {
                    Start = start,
                    End = Dt(e, "e"),
                    PlannedHours = e.TryGetProperty("p", out var p) && p.ValueKind == JsonValueKind.Number ? p.GetDouble() : 0,
                    Kind = Str(e, "k") is { Length: > 0 } k ? k : Work,
                    From = Str(e, "f"),
                    To = Str(e, "t"),
                    Executor = Str(e, "x"),
                });
            }
        }
        catch (JsonException)
        {
        }
        return list;
    }

    /// <summary>launch_json с записанным журналом; прочие поля не трогаются.</summary>
    public static string Write(string? launchJson, IReadOnlyList<TaskRun> runs)
    {
        var root = Parse(launchJson);
        if (runs.Count == 0)
        {
            root.Remove(Key);
            return root.ToJsonString();
        }
        var arr = new JsonArray();
        foreach (var r in runs.Skip(Math.Max(runs.Count - Limit, 0)))
        {
            var o = new JsonObject
            {
                ["s"] = r.Start.ToUniversalTime().ToString("o", CultureInfo.InvariantCulture),
                ["k"] = r.Kind,
                ["f"] = r.From,
            };
            if (r.End is { } end)
            {
                o["e"] = end.ToUniversalTime().ToString("o", CultureInfo.InvariantCulture);
                o["t"] = r.To;
            }
            if (r.Executor.Length > 0)
            {
                o["x"] = r.Executor;
            }
            if (r.PlannedHours > 0)
            {
                o["p"] = Math.Round(r.PlannedHours, 3);
            }
            arr.Add(o);
        }
        root[Key] = arr;
        return root.ToJsonString();
    }

    /// <summary>
    /// Смена статуса задачи: закрыть открытый отрезок (конец — сейчас, конечное состояние —
    /// новое), открыть новый, если задача уходит «в работу» (с планом
    /// <paramref name="plannedHours"/>) или «на паузу».
    /// </summary>
    public static string OnStatus(string? launchJson, string oldStatus, string newStatus,
        double? plannedHours, DateTime now, string? executorId = null)
    {
        if (oldStatus == newStatus)
        {
            return launchJson ?? "{}";
        }
        var runs = Read(launchJson);
        var open = runs.Count > 0 && runs[^1].End is null ? runs[^1] : null;
        var opens = newStatus is TaskStatuses.InProgress or TaskStatuses.Paused;
        if (open is null && !opens)
        {
            return launchJson ?? "{}"; // журнал не меняется — launch_json не переписываем
        }
        if (open is not null)
        {
            open.End = now;
            open.To = newStatus;
        }
        if (newStatus == TaskStatuses.InProgress)
        {
            runs.Add(new TaskRun { Start = now, Kind = Work, From = oldStatus, PlannedHours = plannedHours ?? 0,
                Executor = executorId ?? "" });
        }
        else if (newStatus == TaskStatuses.Paused)
        {
            runs.Add(new TaskRun { Start = now, Kind = Pause, From = oldStatus, Executor = executorId ?? "" });
        }
        return Write(launchJson, runs);
    }

    /// <summary>План ИДУЩЕГО пуска (самооценка агента в ходе работы); пуска нет — без изменений.</summary>
    public static string SetOpenPlan(string? launchJson, double hours)
    {
        var runs = Read(launchJson);
        var open = runs.LastOrDefault(r => r.End is null && r.Kind == Work);
        if (open is null)
        {
            return launchJson ?? "{}";
        }
        open.PlannedHours = hours;
        return Write(launchJson, runs);
    }

    /// <summary>Журнал из прежнего launch_json поверх нового (сохранение формы несёт журнал,
    /// прочитанный при её открытии, — свежий не должен теряться).</summary>
    public static string Keep(string? newLaunchJson, string? oldLaunchJson)
    {
        var old = Read(oldLaunchJson);
        // журнала не было и нет — launch_json формы остаётся как есть, без пересборки
        return old.Count == 0 && Read(newLaunchJson).Count == 0
            ? newLaunchJson ?? "{}"
            : Write(newLaunchJson, old);
    }

    private static JsonObject Parse(string? launchJson)
    {
        try
        {
            return string.IsNullOrWhiteSpace(launchJson) ? [] : JsonNode.Parse(launchJson) as JsonObject ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    private static string Str(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";

    private static DateTime? Dt(JsonElement e, string name) =>
        DateTime.TryParse(Str(e, name), CultureInfo.InvariantCulture,
            DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var d) ? d : null;
}
