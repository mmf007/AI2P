using System.Text.Json;
using AI2P.Connectors;
using AI2P.Storage.Services;
using Xunit;

namespace AI2P.Tests;

/// <summary>
/// T-1054-S0 «Актуализация моделей» (сверка рынка 28.12.2026). Заведены пять облачных записей и одна
/// локальная (Muse-Glimmer-1.5-30B-Local); погашена Ling-3.0-Flash — шлюз убрал её идентификатор.
/// </summary>
public sealed class T1054S0Tests : IDisposable
{
    private const string Local = "Muse-Glimmer-1.5-30B-Local";

    public static readonly (string Name, string Id)[] Added =
    [
        ("Kimi-K3.2-Flash", "kimi-k3.2-flash"),
        ("Hy4.1-Flash", "tencent/hy4.1-flash"),
        ("GLM-5.4", "glm-5.4"),
        ("MiniMax-M4", "minimax-m4"),
        ("Seedance-2.6", "bytedance/seedance-2.6/text-to-video"),
        (Local, "muse-glimmer-1.5-30b"),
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

    public T1054S0Tests()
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

        var text = _f.Files.ReadText(model.ProfilePath);
        var profile = ModelProfile.Parse(text);
        using var scope = JsonDocument.Parse(_f.Files.ReadText(model.CapabilitiesPath));

        Assert.Equal(expected, profile.Model);
        Assert.Equal(expected, scope.RootElement.GetProperty("id").GetString());
        Assert.False(profile.Prompter.Required, $"{name}: суфлёр нужен только записям ComfyUI");
        Assert.DoesNotContain(model.Id, AiModelService.RetiredSeedModels);

        var manifest = ModelInstallManifest.Parse(text);
        if (name == Local)
        {
            Assert.Equal(15686273120L, manifest!.TotalSize);
        }
        else
        {
            Assert.Null(manifest);
        }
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
            Assert.Contains("(" + name + ".md)", readme);
        }
    }

    [Fact]
    public void Ling_3_0_Flash_Is_Retired_But_Kept()
    {
        var model = _f.Models.List().Single(m => m.Name == "Ling-3.0-Flash");

        Assert.False(model.IsActive);
        Assert.Contains(model.Id, AiModelService.RetiredSeedModels);
    }
}
