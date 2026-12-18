using System.Text.Json;
using AI2P.Connectors;
using AI2P.Storage.Services;
using Xunit;

namespace AI2P.Tests;

/// <summary>
/// T-959-S0 «Актуализация моделей» (сверка рынка 14.12.2026). После прошлого обхода (T-952-S0,
/// 07.12.2026) заведены GPT-6.3-Astra (облачная) и Qwen4-35B-A3B-Local (локальная llama.cpp,
/// пропущенная прошлым обходом). Погашены GPT-6-Astra/Sol/Luna (вышли 6.1, 6.2, 6.3) и
/// Qwen3.6-35B-A3B-Local / Qwen3.6-27B-Local (вышли 3.7, 3.8, 4) — записи НЕ удалены.
/// </summary>
public sealed class T959S0Tests : IDisposable
{
    public static readonly (string Name, string Id)[] Added =
    [
        ("GPT-6.3-Astra", "gpt-6.3-astra"),
        ("Qwen4-35B-A3B-Local", "qwen4-35b-a3b"),
    ];

    /// <summary>Облачные записи, погашенные этим заданием.</summary>
    public static readonly string[] RetiredCloud = ["GPT-6-Astra", "GPT-6-Sol", "GPT-6-Luna"];

    /// <summary>Локальные записи, погашенные этим заданием (активность — строкой сервера).</summary>
    public static readonly string[] RetiredLocal = ["Qwen3.6-35B-A3B-Local", "Qwen3.6-27B-Local"];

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

    public T959S0Tests()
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

    [Fact]
    public void Local_Qwen4_Has_A_Two_Part_Manifest()
    {
        var model = Model("Qwen4-35B-A3B-Local");
        var manifest = ModelInstallManifest.Parse(_f.Files.ReadText(model.ProfilePath));
        Assert.NotNull(manifest);
        Assert.Equal(2, manifest!.Files.Count);
        Assert.Equal(23664328800L + 11520258240L, manifest.Files.Sum(f => f.Size));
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
        foreach (var name in RetiredCloud.Concat(RetiredLocal))
        {
            var model = models.SingleOrDefault(m => m.Name == name);
            Assert.NotNull(model);                       // запись НЕ удалена
            Assert.Contains(model!.Id, AiModelService.RetiredSeedModels);
        }
        foreach (var name in RetiredCloud)
        {
            Assert.False(models.Single(m => m.Name == name).IsActive, $"{name} должна быть погашена");
        }
    }
}
