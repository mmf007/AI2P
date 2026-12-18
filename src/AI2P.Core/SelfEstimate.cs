using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace AI2P.Core;

/// <summary>
/// САМООЦЕНКА длительности задачи (T-968-S0): флажок «самооценка» справа от поля
/// «Длительность (план)». Включён (по умолчанию) — исполнитель перед работой сам оценивает
/// время и заполняет длительность, после чего флажок снимается. Агент, создающий задачу и
/// сам указавший длительность, ставит флажок в false.
///
/// <para>Хранится в launch_json задачи ОТРИЦАТЕЛЬНЫМ флагом <see cref="OffFlag"/>: отсутствие
/// флага = самооценка включена. Так умолчание «true» достаётся всем задачам, включая
/// созданные мимо формы и приехавшие репликацией от сервера прежней версии, а схема БД не
/// меняется (launch_json уже реплицируется).</para>
/// </summary>
public static class SelfEstimate
{
    /// <summary>Имя флага launch_json «самооценка выключена / уже сделана».</summary>
    public const string OffFlag = "noSelfEstimate";

    /// <summary>Ждёт ли задача самооценки (флаг не стоит).</summary>
    public static bool IsOn(string? launchJson)
    {
        if (string.IsNullOrWhiteSpace(launchJson))
        {
            return true;
        }
        try
        {
            using var doc = JsonDocument.Parse(launchJson);
            return !(doc.RootElement.ValueKind == JsonValueKind.Object
                     && doc.RootElement.TryGetProperty(OffFlag, out var v)
                     && v.ValueKind == JsonValueKind.True);
        }
        catch (JsonException)
        {
            return true;
        }
    }

    /// <summary>launch_json с включённой (<paramref name="on"/>=true) или выключенной самооценкой;
    /// прочие поля не трогаются.</summary>
    public static string With(string? launchJson, bool on)
    {
        JsonObject root;
        try
        {
            root = string.IsNullOrWhiteSpace(launchJson) ? [] : JsonNode.Parse(launchJson) as JsonObject ?? [];
        }
        catch (JsonException)
        {
            root = [];
        }
        if (on)
        {
            root.Remove(OffFlag);
        }
        else
        {
            root[OffFlag] = true;
        }
        return root.ToJsonString();
    }

    // прогресс tqdm в консоли ComfyUI: " 15%|███   | 3/20 [00:12<01:08,  4.02s/it]"
    private static readonly Regex TqdmRx = new(
        @"\|\s*(\d+)/(\d+)\s*\[(?<el>[\d:]+)<(?<rem>[\d:]+)", RegexOptions.Compiled);

    /// <summary>
    /// Оценка полного времени генерации из строки прогресса ComfyUI (tqdm «[прошло&lt;осталось»),
    /// в часах; null — в строке оценки нет. Берётся прошло + осталось: это то, что ComfyUI сам
    /// показывает как ожидаемое время шага выборки.
    /// </summary>
    public static double? HoursFromProgressLine(string line)
    {
        var m = TqdmRx.Match(line);
        if (!m.Success)
        {
            return null;
        }
        var done = int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
        if (done <= 0)
        {
            return null;   // на нулевом шаге «осталось» ещё не посчитано (стоит «?»)
        }
        var seconds = Seconds(m.Groups["el"].Value) + Seconds(m.Groups["rem"].Value);
        if (seconds is not > 0)
        {
            return null;
        }
        // не меньше минуты: длительность в карточке в часах с шагом 0.01
        return Math.Round(Math.Max(seconds.Value, 60) / 3600.0, 2);
    }

    private static double? Seconds(string hms)
    {
        double total = 0;
        foreach (var part in hms.Split(':'))
        {
            if (!int.TryParse(part, NumberStyles.Integer, CultureInfo.InvariantCulture, out var n))
            {
                return null;
            }
            total = total * 60 + n;
        }
        return total;
    }
}
