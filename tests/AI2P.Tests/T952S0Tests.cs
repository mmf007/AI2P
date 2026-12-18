using System.Text.Json;
using AI2P.Connectors;
using AI2P.Storage.Services;
using Xunit;

namespace AI2P.Tests;

/// <summary>
/// T-952-S0 «Актуализация моделей» (сверка рынка 07.12.2026). После прошлого обхода (T-767-S0,
/// 17.11.2026) заведены пять текстовых записей: GPT-6.2-Astra, GPT-6.2-Sol, Gemini-4-Neon,
/// Inkling-2-Mini, Ling-3.2-Air. Погашены GPT-5.6-Sol и GPT-5.6-Terra: после 5.6 у OpenAI
/// вышли GPT-6, 6.1 и 6.2 — три более старших версии семейства.
///
/// Проверяется то же, что у T767S0Tests, плюс гашение: записи погашены, но НЕ удалены.
/// Идентификаторы и цены сверены запросом к каталогу openrouter.ai/api/v1/models.
/// </summary>
public sealed class T952S0Tests : IDisposable
{
    /// <summary>Записи, заведённые этим заданием, и их идентификатор у провайдера.</summary>
    public static readonly (string Name, string Id)[] Added =
    [
        ("GPT-6.2-Astra", "gpt-6.2-astra"),
        ("GPT-6.2-Sol", "gpt-6.2-sol"),
        ("Gemini-4-Neon", "gemini-4-neon"),
        ("Inkling-2-Mini", "thinkingmachines/inkling-2-mini"),
        ("Ling-3.2-Air", "inclusionai/ling-3.2-air"),
    ];

    /// <summary>Записи, погашенные этим заданием по правилу «три более старших версии».</summary>
    public static readonly string[] Retired = ["GPT-5.6-Sol", "GPT-5.6-Terra"];

    public static TheoryData<string> Names()
    {
        var data = new TheoryData<string>();
        foreach (var (name, _) in Added)
        {
            data.Add(name);
        }
        return data;
    }

    private readonly StorageFixture _f = new();

    public T952S0Tests()
    {
        _f.RefData.Seed();
        _f.Models.Seed();
    }

    public void Dispose() => _f.Dispose();

    private AI2P.Core.Entities.AiModel Model(string name) =>
        _f.Models.List().Single(m => m.Name == name);

    [Theory]
    [MemberData(nameof(Names))]
    public void Profile_And_Scope_Name_The_Same_Model(string name)
    {
        var model = Model(name);
        var expected = Added.Single(a => a.Name == name).Id;

        var profile = ModelProfile.Parse(_f.Files.ReadText(model.ProfilePath));
        using var scope = JsonDocument.Parse(_f.Files.ReadText(model.CapabilitiesPath));

        Assert.Equal(expected, profile.Model);
        Assert.Equal(expected, scope.RootElement.GetProperty("id").GetString());
        Assert.False(profile.Prompter.Required, $"{name}: суфлёр этой записи ни к чему");
    }

    [Theory]
    [MemberData(nameof(Names))]
    public void Model_Has_A_Document_In_Every_Language(string name)
    {
        var dir = AppContext.BaseDirectory;
        while (dir.Length > 0 && !Directory.Exists(Path.Combine(dir, "doc", "ru", "models")))
        {
            dir = Directory.GetParent(dir)?.FullName ?? "";
        }
        Assert.NotEqual("", dir);

        foreach (var lang in T347S0Tests.Langs)
        {
            var path = Path.Combine(dir, "doc", lang, "models", name + ".md");
            Assert.True(File.Exists(path), $"нет документа модели: {path}");
            var readme = File.ReadAllText(Path.Combine(dir, "doc", lang, "models", "README.md"));
            Assert.Contains(name + ".md", readme);
        }
    }

    [Fact]
    public void Outdated_Models_Are_Switched_Off_But_Kept()
    {
        var models = _f.Models.List();
        foreach (var name in Retired)
        {
            var model = models.SingleOrDefault(m => m.Name == name);
            Assert.NotNull(model);                       // запись НЕ удалена
            Assert.False(model!.IsActive, $"{name} должна быть погашена");
            Assert.Contains(model.Id, AiModelService.RetiredSeedModels);
        }
    }
}
