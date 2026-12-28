using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using AI2P.Core;
using AI2P.Core.Entities;
using Serilog;

namespace AI2P.Connectors;

/// <summary>
/// ЭКСПОРТ ЗАДАЧИ ВО ВНЕШНЮЮ СИСТЕМУ (T-949-S0) — обратная сторона импорта по ссылке.
/// Задача, созданная в AI2P (ссылки импорта у неё нет), заводится карточкой Trello, задачей
/// GitHub, issue GitLab либо страницей HTML на диске; адрес созданного уходит в ТО ЖЕ поле
/// задачи, что у импорта (<see cref="TaskItem.ImportUrl"/>), а внешний ключ — в
/// <see cref="TaskItem.ExternalRef"/> в том же виде, что у импортёра. Поэтому дальше задача
/// ничем не отличается от импортированной: кнопка «обновить из источника» и выкладка
/// результатов обратно (T-107-S0) работают как раньше.
///
/// Куда класть и кого назначить — ДОПОЛНИТЕЛЬНЫЕ поля записи справочника импортов (params_json),
/// у каждого вида свои: <see cref="TrelloBoard"/>/<see cref="TrelloList"/>/<see cref="Member"/>
/// у Trello, <see cref="GitHubRepo"/>/<see cref="Member"/> у GitHub, <see cref="Member"/> у GitLab
/// (проект берётся из поля импорта), <see cref="HtmlDir"/> у «Публичного HTML».
/// </summary>
public static class TaskExport
{
    /// <summary>Доска Trello для новых карточек: имя, короткий код или ссылка; пусто — фильтр импорта.</summary>
    public const string TrelloBoard = "exportBoard";

    /// <summary>Список доски Trello (колонка) по имени; пусто — первый список доски.</summary>
    public const string TrelloList = "exportList";

    /// <summary>Репозиторий GitHub «владелец/репозиторий»; пусто — владелец и отбор импорта.</summary>
    public const string GitHubRepo = "exportRepo";

    /// <summary>Логин пользователя внешней системы, которого назначить на задачу; пусто — никого.</summary>
    public const string Member = "exportMember";

    /// <summary>Каталог для страниц HTML (полный путь); пусто — каталог задачи в данных организации.</summary>
    public const string HtmlDir = "exportDir";

    /// <summary>Итог экспорта: адрес созданного во внешней системе и внешний ключ задачи.</summary>
    public sealed record Result(string Url, string ExternalRef);

    /// <summary>Виды источников, в которые экспорт умеет писать (Figma — только чтение макета).</summary>
    public static bool Supports(string? kind) =>
        kind is not null && (kind.Equals(ImportKinds.Trello, StringComparison.OrdinalIgnoreCase)
                             || kind.Equals(ImportKinds.GitHub, StringComparison.OrdinalIgnoreCase)
                             || kind.Equals(ImportKinds.GitLab, StringComparison.OrdinalIgnoreCase)
                             || kind.Equals(ImportKinds.HtmlFile, StringComparison.OrdinalIgnoreCase));

    /// <summary>Строковое поле params_json записи справочника; нет или не строка — пусто.</summary>
    public static string Param(string? paramsJson, string name)
    {
        try
        {
            using var doc = JsonDocument.Parse(string.IsNullOrWhiteSpace(paramsJson) ? "{}" : paramsJson);
            return doc.RootElement.ValueKind == JsonValueKind.Object
                   && doc.RootElement.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String
                ? v.GetString()!.Trim()
                : "";
        }
        catch (JsonException)
        {
            return "";
        }
    }

    /// <summary>Текст задачи для внешней системы: описание и (если есть) критерии приёмки,
    /// ссылки на файлы хранилища AI2P снаружи не откроются — они остаются как есть.</summary>
    public static string Body(string description, string acceptance, string acceptanceHeading)
    {
        var sb = new StringBuilder(description.Trim());
        if (acceptance.Trim().Length > 0)
        {
            if (sb.Length > 0)
            {
                sb.Append("\n\n");
            }
            sb.Append("## ").Append(acceptanceHeading).Append("\n\n").Append(acceptance.Trim());
        }
        return sb.ToString();
    }

    /// <summary>Ответ внешней системы не 2xx — текст для человека с кодом и началом ответа.</summary>
    internal static async Task<string> ReadOkAsync(HttpResponseMessage response, string system,
        CancellationToken ct)
    {
        var body = await response.Content.ReadAsStringAsync(ct);
        if (!response.IsSuccessStatusCode)
        {
            var preview = body.Length <= 300 ? body : body[..300] + "…";
            Log.ForContext("SourceContext", nameof(TaskExport))
                .Warning("Экспорт задачи в {System}: HTTP {Status}: {Body}", system,
                    (int)response.StatusCode, preview);
            throw new InvalidOperationException(Loc.T("msg.taskExport.8", system,
                (int)response.StatusCode, preview));
        }
        return body;
    }

    /// <summary>Имя доски в виде слага адреса Trello: строчные буквы и цифры, остальное — один дефис.</summary>
    internal static string Slug(string name)
    {
        var sb = new System.Text.StringBuilder();
        foreach (var ch in Uri.UnescapeDataString(name ?? "").ToLowerInvariant())
        {
            if (char.IsLetterOrDigit(ch))
            {
                sb.Append(ch);
            }
            else if (sb.Length > 0 && sb[^1] != '-')
            {
                sb.Append('-');
            }
        }
        return sb.ToString().Trim('-');
    }

    private static readonly System.Text.RegularExpressions.Regex ImageRx =
        new(@"!\[[^\]]*\]\(\s*<?([^)\s>]+)>?(?:\s+""[^""]*"")?\s*\)|<img\b[^>]*?\bsrc\s*=\s*[""']([^""']+)[""']",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase);

    /// <summary>Адреса картинок описания: разметка ![..](адрес) и тег &lt;img src&gt; (T-956-S0).</summary>
    public static IEnumerable<string> ImageUrls(string text) =>
        ImageRx.Matches(text ?? "")
            .Select(m => m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value)
            .Where(u => u.Length > 0)
            .Distinct(StringComparer.Ordinal)
            .ToList();

    /// <summary>Замена адресов картинок по словарю «прежний → новый» только внутри ссылок на картинки.</summary>
    public static string ReplaceImageUrls(string text, IReadOnlyDictionary<string, string> map) =>
        ImageRx.Replace(text ?? "", m =>
        {
            var g = m.Groups[1].Success ? m.Groups[1] : m.Groups[2];
            return map.TryGetValue(g.Value, out var to)
                ? m.Value[..(g.Index - m.Index)] + to + m.Value[(g.Index - m.Index + g.Length)..]
                : m.Value;
        });

    /// <summary>Тип содержимого картинки по расширению файла.</summary>
    public static string ImageContentType(string path) =>
        Path.GetExtension(path).ToLowerInvariant() switch
        {
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".gif" => "image/gif",
            ".webp" => "image/webp",
            ".svg" => "image/svg+xml",
            ".bmp" => "image/bmp",
            _ => "application/octet-stream",
        };

    /// <summary>
    /// Разбор адреса файла хранилища AI2P из описания задачи: «…api/files/raw?path=…» (путь от
    /// корня данных организации) либо «…api/files/project?projectId=…&amp;path=…» (папка проекта).
    /// Вернёт (projectId или null, относительный путь) либо null, если адрес не наш.
    /// </summary>
    public static (string? ProjectId, string Path)? ParseStoreLink(string url)
    {
        var q = url.IndexOf('?');
        if (q < 0)
        {
            return null;
        }
        var head = url[..q].TrimEnd('/');
        var raw = head.EndsWith("api/files/raw", StringComparison.OrdinalIgnoreCase);
        var proj = head.EndsWith("api/files/project", StringComparison.OrdinalIgnoreCase);
        if (!raw && !proj)
        {
            return null;
        }
        string path = "", projectId = "";
        foreach (var pair in url[(q + 1)..].Split('#')[0].Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var eq = pair.IndexOf('=');
            if (eq <= 0)
            {
                continue;
            }
            var value = Uri.UnescapeDataString(pair[(eq + 1)..].Replace('+', ' '));
            switch (pair[..eq].ToLowerInvariant())
            {
                case "path": path = value; break;
                case "projectid": projectId = value; break;
            }
        }
        if (path.Length == 0 || (proj && projectId.Length == 0))
        {
            return null;
        }
        return (proj ? projectId : null, path);
    }

    internal static string Str(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v)
            ? v.ValueKind switch
            {
                JsonValueKind.String => v.GetString() ?? "",
                JsonValueKind.Number => v.GetRawText(),
                _ => "",
            }
            : "";
}

public sealed partial class TrelloImporter
{
    /// <summary>Предел длины описания карточки у Trello.</summary>
    private const int MaxCardDesc = 16384;

    /// <summary>
    /// Экспорт задачи карточкой Trello (T-949-S0): доска из поля «доска для экспорта»
    /// (пусто — фильтр по имени доски, заданный для импорта), список по имени (пусто — первый),
    /// участник по логину. Вернётся короткая ссылка карточки и внешний ключ «trello:&lt;id&gt;».
    /// </summary>
    public async Task<TaskExport.Result> ExportTaskAsync(ImportSource source, string title,
        string body, DateTime? due, CancellationToken ct = default, Func<string, string?>? localFile = null)
    {
        var p = SourceParams.Parse(source.ParamsJson);
        var auth = ResolveAuth(p);
        var boardWanted = TaskExport.Param(source.ParamsJson, TaskExport.TrelloBoard);
        if (boardWanted.Length == 0)
        {
            boardWanted = p.Filter;
        }
        if (boardWanted.Length == 0)
        {
            throw new InvalidOperationException(Loc.T("msg.taskExport.4"));
        }
        // ссылка на доску https://trello.com/b/<код>/… — берём короткий код
        var marker = boardWanted.IndexOf("trello.com/b/", StringComparison.OrdinalIgnoreCase);
        if (marker >= 0)
        {
            var code = boardWanted[(marker + "trello.com/b/".Length)..];
            var end = code.IndexOfAny(['/', '?', '#']);
            boardWanted = end >= 0 ? code[..end] : code;
        }
        try
        {
            var boardsJson = await GetAsync(
                $"{BaseUrl}/members/me/boards?filter=open&fields=name,shortLink&{auth.Query}", ct);
            string boardId = "", boardName = "";
            using (var doc = JsonDocument.Parse(boardsJson))
            {
                var boards = doc.RootElement.EnumerateArray()
                    .Select(b => (Id: Str(b, "id"), Name: Str(b, "name"), Short: Str(b, "shortLink")))
                    .ToList();
                var hit = boards.FirstOrDefault(b => b.Id == boardWanted || b.Short == boardWanted);
                if (hit.Id is null)
                {
                    hit = boards.FirstOrDefault(b => b.Name.Equals(boardWanted, StringComparison.OrdinalIgnoreCase));
                }
                if (hit.Id is null)
                {
                    hit = boards.FirstOrDefault(b => b.Name.Contains(boardWanted, StringComparison.OrdinalIgnoreCase));
                }
                if (hit.Id is null)
                {
                    // имя из адреса доски (…/b/<код>/<слаг>): Trello заменяет пробелы и знаки дефисами
                    var slug = TaskExport.Slug(boardWanted);
                    if (slug.Length > 0)
                    {
                        hit = boards.FirstOrDefault(b => TaskExport.Slug(b.Name) == slug);
                    }
                }
                if (hit.Id is null)
                {
                    // доски рабочего пространства, где аккаунт не участник, в members/me/boards
                    // не попадают — по короткому коду или ссылке спрашиваем доску напрямую
                    if (System.Text.RegularExpressions.Regex.IsMatch(boardWanted, "^[A-Za-z0-9]{8,24}$"))
                    {
                        try
                        {
                            var oneJson = await GetAsync(
                                $"{BaseUrl}/boards/{Uri.EscapeDataString(boardWanted)}?fields=name&{auth.Query}", ct);
                            using var one = JsonDocument.Parse(oneJson);
                            hit = (Str(one.RootElement, "id"), Str(one.RootElement, "name"), boardWanted);
                            if (hit.Id.Length == 0)
                            {
                                hit = default;
                            }
                        }
                        catch (TrelloApiException)
                        {
                            hit = default;
                        }
                    }
                }
                if (hit.Id is null)
                {
                    var names = string.Join(", ", boards.Select(b => $"«{b.Name}»"));
                    throw new InvalidOperationException(Loc.T("msg.taskExport.10", boardWanted,
                        names.Length > 0 ? names : "—"));
                }
                (boardId, boardName) = (hit.Id, hit.Name ?? "");
            }

            var listWanted = TaskExport.Param(source.ParamsJson, TaskExport.TrelloList);
            var listsJson = await GetAsync(
                $"{BaseUrl}/boards/{Uri.EscapeDataString(boardId)}/lists?filter=open&fields=name&{auth.Query}", ct);
            string listId;
            using (var doc = JsonDocument.Parse(listsJson))
            {
                var lists = doc.RootElement.EnumerateArray()
                    .Select(l => (Id: Str(l, "id"), Name: Str(l, "name"))).ToList();
                var hit = listWanted.Length == 0
                    ? lists.FirstOrDefault()
                    : lists.FirstOrDefault(l => l.Name.Equals(listWanted, StringComparison.OrdinalIgnoreCase));
                if (hit.Id is null)
                {
                    throw new InvalidOperationException(Loc.T("msg.taskExport.5", boardName, listWanted));
                }
                listId = hit.Id;
            }

            var fields = new List<KeyValuePair<string, string>>
            {
                new("idList", listId),
                new("name", title),
                new("desc", body.Length <= MaxCardDesc ? body : body[..MaxCardDesc]),
                new("pos", "bottom"),
            };
            if (due is { } d)
            {
                fields.Add(new("due", d.ToUniversalTime().ToString("o")));
            }
            var member = TaskExport.Param(source.ParamsJson, TaskExport.Member).TrimStart('@');
            if (member.Length > 0)
            {
                var memberJson = await GetAsync(
                    $"{BaseUrl}/members/{Uri.EscapeDataString(member)}?fields=id&{auth.Query}", ct);
                using var doc = JsonDocument.Parse(memberJson);
                fields.Add(new("idMembers", Str(doc.RootElement, "id")));
            }
            Logger.Information("Экспорт задачи в Trello: доска {Board}, список {List}", boardName, listId);
            using var request = new HttpRequestMessage(HttpMethod.Post, $"{BaseUrl}/cards?{auth.Query}")
            {
                Content = new FormUrlEncodedContent(fields),
            };
            using var response = await Client.SendAsync(request, ct);
            var json = await TaskExport.ReadOkAsync(response, "Trello", ct);
            using var card = JsonDocument.Parse(json);
            var id = Str(card.RootElement, "id");
            var url = Str(card.RootElement, "shortUrl");
            if (localFile is not null)
            {
                await UploadImagesAsync(id, fields[2].Value, localFile, auth, ct);
            }
            return new TaskExport.Result(url.Length > 0 ? url : Str(card.RootElement, "url"), $"trello:{id}");
        }
        catch (TrelloApiException ex)
        {
            throw Explained(ex, auth);
        }
    }

    /// <summary>
    /// Картинки описания, лежащие в хранилище AI2P (T-956-S0): снаружи их адреса не открываются,
    /// поэтому каждый такой файл заливается вложением карточки, а ссылка в описании меняется на
    /// адрес вложения. Файл, который найти не удалось, остаётся ссылкой как был; сбой заливки
    /// одной картинки экспорт не прерывает — карточка уже создана.
    /// </summary>
    private async Task UploadImagesAsync(string cardId, string desc, Func<string, string?> localFile,
        Auth auth, CancellationToken ct)
    {
        var replaced = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var src in TaskExport.ImageUrls(desc))
        {
            if (replaced.ContainsKey(src) || localFile(src) is not { } path || !File.Exists(path))
            {
                continue;
            }
            try
            {
                using var form = new MultipartFormDataContent();
                var file = new ByteArrayContent(await File.ReadAllBytesAsync(path, ct));
                file.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(
                    TaskExport.ImageContentType(path));
                form.Add(file, "file", Path.GetFileName(path));
                form.Add(new StringContent(Path.GetFileName(path)), "name");
                using var request = new HttpRequestMessage(HttpMethod.Post,
                    $"{BaseUrl}/cards/{Uri.EscapeDataString(cardId)}/attachments?{auth.Query}") { Content = form };
                using var response = await Client.SendAsync(request, ct);
                var json = await TaskExport.ReadOkAsync(response, "Trello", ct);
                using var att = JsonDocument.Parse(json);
                var attUrl = Str(att.RootElement, "url");
                if (attUrl.Length > 0)
                {
                    replaced[src] = attUrl;
                }
            }
            catch (Exception ex) when (ex is IOException or HttpRequestException or InvalidOperationException
                                           or JsonException)
            {
                Logger.Warning("Экспорт в Trello: картинку {File} залить не удалось: {Error}", path, ex.Message);
            }
        }
        if (replaced.Count == 0)
        {
            return;
        }
        var newDesc = TaskExport.ReplaceImageUrls(desc, replaced);
        using var put = new HttpRequestMessage(HttpMethod.Put,
            $"{BaseUrl}/cards/{Uri.EscapeDataString(cardId)}?{auth.Query}")
        {
            Content = new FormUrlEncodedContent([new("desc", newDesc.Length <= MaxCardDesc ? newDesc : newDesc[..MaxCardDesc])]),
        };
        using var putResponse = await Client.SendAsync(put, ct);
        await TaskExport.ReadOkAsync(putResponse, "Trello", ct);
    }
}

public sealed partial class GitHubImporter
{
    /// <summary>
    /// Экспорт задачи задачей GitHub (T-949-S0): репозиторий из поля «репозиторий для экспорта»
    /// (пусто — «владелец/отбор» импорта), исполнитель по логину. Вернётся адрес задачи на
    /// github.com и внешний ключ «github:&lt;id&gt;».
    /// </summary>
    public async Task<TaskExport.Result> ExportTaskAsync(ImportSource source, string title,
        string body, CancellationToken ct = default)
    {
        EnsureGitHub(source);
        var p = SourceParams.Parse(source.ParamsJson);
        var auth = ResolveAuth(p);
        var repo = TaskExport.Param(source.ParamsJson, TaskExport.GitHubRepo);
        if (repo.Length == 0 && p.Login.Length > 0 && p.Filter.Length > 0 && !p.Filter.Contains('/'))
        {
            repo = $"{p.Login}/{p.Filter}";
        }
        var parts = repo.Split('/', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length != 2)
        {
            throw new InvalidOperationException(Loc.T("msg.taskExport.6"));
        }
        var member = TaskExport.Param(source.ParamsJson, TaskExport.Member).TrimStart('@');
        var payload = new Dictionary<string, object> { ["title"] = title, ["body"] = body };
        if (member.Length > 0)
        {
            payload["assignees"] = new[] { member };
        }
        var url = $"{BaseUrl}/repos/{Uri.EscapeDataString(parts[0])}/{Uri.EscapeDataString(parts[1])}/issues";
        Logger.Information("GitHub API: POST {Url}", url);
        using var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = JsonContent.Create(payload),
        };
        request.Headers.TryAddWithoutValidation("Authorization", $"Bearer {auth.Token}");
        request.Headers.TryAddWithoutValidation("Accept", "application/vnd.github+json");
        request.Headers.TryAddWithoutValidation("X-GitHub-Api-Version", "2022-11-28");
        request.Headers.TryAddWithoutValidation("User-Agent", UserAgent);
        using var response = await Client.SendAsync(request, ct);
        var json = await TaskExport.ReadOkAsync(response, "GitHub", ct);
        using var doc = JsonDocument.Parse(json);
        return new TaskExport.Result(TaskExport.Str(doc.RootElement, "html_url"),
            ExternalRefOf(TaskExport.Str(doc.RootElement, "id")));
    }
}

public sealed partial class GitLabImporter
{
    /// <summary>
    /// Экспорт задачи в issue GitLab (T-949-S0): сервер и проект — те же поля, что у импорта,
    /// исполнитель по логину, срок — due_date. Вернётся web_url issue и внешний ключ того же
    /// вида, что ставит импорт.
    /// </summary>
    public async Task<TaskExport.Result> ExportTaskAsync(ImportSource source, string title,
        string body, DateTime? due, CancellationToken ct = default)
    {
        EnsureKind(source);
        var p = SourceParams.Parse(source.ParamsJson);
        if (p.Project.Length == 0)
        {
            throw new InvalidOperationException(Loc.T("msg.taskExport.7"));
        }
        var auth = ResolveAuth(p);
        var api = $"{p.Host}/api/v4";
        var payload = new Dictionary<string, object> { ["title"] = title, ["description"] = body };
        if (due is { } d)
        {
            payload["due_date"] = d.ToString("yyyy-MM-dd");
        }
        var member = TaskExport.Param(source.ParamsJson, TaskExport.Member).TrimStart('@');
        if (member.Length > 0)
        {
            var usersJson = await GetAsync($"{api}/users?username={Uri.EscapeDataString(member)}", auth, ct);
            using var users = JsonDocument.Parse(usersJson);
            var first = users.RootElement.ValueKind == JsonValueKind.Array
                ? users.RootElement.EnumerateArray().FirstOrDefault()
                : default;
            if (first.ValueKind == JsonValueKind.Object && first.TryGetProperty("id", out var uid))
            {
                payload["assignee_ids"] = new[] { uid.GetInt64() };
            }
        }
        var url = $"{api}/projects/{Uri.EscapeDataString(p.Project)}/issues";
        Logger.Information("GitLab API: POST {Url}", url);
        using var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = JsonContent.Create(payload),
        };
        request.Headers.TryAddWithoutValidation("PRIVATE-TOKEN", auth.Token);
        using var response = await Client.SendAsync(request, ct);
        var json = await TaskExport.ReadOkAsync(response, "GitLab", ct);
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        long.TryParse(TaskExport.Str(root, "iid"), out var iid);
        return new TaskExport.Result(TaskExport.Str(root, "web_url"),
            ExternalRefOf(p.Host, TaskExport.Str(root, "project_id"), iid));
    }
}
