using System.Text.Json;
using AI2P.Connectors;
using AI2P.Storage.Services;
using Xunit;

namespace AI2P.Tests;

/// <summary>
/// T-1003-S0 «Актуализация моделей» (сверка рынка 22.12.2026). После прошлого обхода (T-959-S0,
/// 14.12.2026) заведены шесть облачных текстовых записей: Claude-Opus-5.6, Claude-Sonnet-5.6,
/// Gemini-Helium, Mistral-5-Flash, Mistral-5-Nano, Muse-Ember-1.1. Гасить в этот обход нечего.
/// </summary>
public sealed class T1003S0Tests : IDisposable
{
    public static readonly (string Name, string Id)[] Added =
    [
        ("Claude-Opus-5.6", "claude-opus-5-6"),
        ("Claude-Sonnet-5.6", "claude-sonnet-5-6"),
        ("Gemini-Helium", "gemini-helium"),
        ("Mistral-5-Flash", "mistral-5-flash"),
        ("Mistral-5-Nano", "mistral-5-nano"),
        ("Muse-Ember-1.1", "meta/muse-ember-1.1"),
    ];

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

    public T1003S0Tests()
    {
        _f.RefData.Seed();
        _f.Models.Seed();
    }

    public void Dispose() => _f.Dispose();

    [Theory]
    [MemberData(nameof(Names))]
    public void Profile_And_Scope_Name_The_Same_Model(string name)
    {
        var model = _f.Models.List().Single(m => m.Name == name);
        var expected = Added.Single(a => a.Name == name).Id;

        var profile = ModelProfile.Parse(_f.Files.ReadText(model.ProfilePath));
        using var scope = JsonDocument.Parse(_f.Files.ReadText(model.CapabilitiesPath));

        Assert.Equal(expected, profile.Model);
        Assert.Equal(expected, scope.RootElement.GetProperty("id").GetString());
        Assert.False(profile.Prompter.Required, $"{name}: суфлёр облачной текстовой записи ни к чему");
        Assert.Null(ModelInstallManifest.Parse(_f.Files.ReadText(model.ProfilePath)));
        Assert.DoesNotContain(model.Id, AiModelService.RetiredSeedModels);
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
}
