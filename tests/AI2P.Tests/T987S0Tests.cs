using AI2P.Connectors;
using AI2P.Core;
using AI2P.Server;
using AI2P.Storage.Services;
using Xunit;

namespace AI2P.Tests;

/// <summary>
/// T-987-S0: модели DINOv2 в справочнике моделей и в репозитории моделей сервера. Четыре
/// записи с манифестом установки (веса ложатся в &lt;репозиторий&gt;/models/dinov2/&lt;вариант&gt;),
/// операции плагина model.dinov2 называют свою запись полем model и читают веса из
/// {modelDir}, программа в сеть не ходит; кэши настройки пакетов — в каталоге пакетов.
/// </summary>
public sealed class T987S0Tests : IDisposable
{
    private readonly StorageFixture _f = new();
    private readonly string _repoDir;

    public T987S0Tests()
    {
        _repoDir = Path.Combine(_f.Dir, "models-repo");
        _f.Models.Seed();
    }

    public void Dispose() => _f.Dispose();

    private ModelInstallService NewService() => new(_f.Models, _f.Files, _f.Events, () => _repoDir);

    /// <summary>Имя записи → вариант, размер model.safetensors (HF ?blobs=true, 18.12.2026),
    /// размерность вектора.</summary>
    public static TheoryData<string, string, long, int> Records() => new()
    {
        { "DINOv2-ViT-S-14", "small", 88249960L, 384 },
        { "DINOv2-ViT-B-14", "base", 346345912L, 768 },
        { "DINOv2-ViT-L-14", "large", 1217522888L, 1024 },
        { "DINOv2-ViT-g-14", "giant", 4546005432L, 1536 },
    };

    private static readonly string[] Languages = ["ru", "en", "es", "pt", "zh-cn"];

    [Theory]
    [MemberData(nameof(Records))]
    public void Record_Has_Install_Manifest_With_Exact_Weights(string name, string variant,
        long weights, int dim)
    {
        var model = _f.Models.List().Single(m => m.Name == name);
        Assert.True(model.IsLocal);
        Assert.False(model.IsCustom);

        var manifest = NewService().Manifest(model.Id);
        Assert.NotNull(manifest);
        Assert.Equal("dinov2/" + variant, manifest!.Group);
        Assert.Equal(["dinov2-python"], manifest.Packages);
        Assert.Equal(["config.json", "preprocessor_config.json", "model.safetensors"],
            manifest.Files.Select(f => f.Name));
        var file = manifest.Files.Single(f => f.Name == "model.safetensors");
        Assert.Equal(weights, file.Size);
        Assert.Equal($"https://huggingface.co/facebook/dinov2-{variant}/resolve/main/model.safetensors",
            file.Url);
        Assert.Contains($"\"dim\": {dim}", _f.Files.ReadText(model.ProfilePath));
    }

    [Theory]
    [MemberData(nameof(Records))]
    public void Weights_Go_Into_The_Models_Repository_Not_The_Hf_Cache(string name, string variant,
        long weights, int dim)
    {
        _ = weights;
        _ = dim;
        var service = NewService();
        var model = _f.Models.List().Single(m => m.Name == name);
        var status = service.Status(model.Id);

        Assert.True(status.HasManifest);
        Assert.Equal(Path.Combine(_repoDir, "models", "dinov2", variant),
            Path.GetFullPath(status.TargetDir));
        Assert.False(status.Installed);
    }

    [Fact]
    public void Records_Are_Not_Picked_As_Ai_Executors()
    {
        // это веса для плагина, а не исполнитель-ИИ: навыков нет, автоподбор их не возьмёт
        foreach (var model in _f.Models.List().Where(m => m.Name.StartsWith("DINOv2-", StringComparison.Ordinal)))
        {
            var scope = _f.Files.ReadText(model.CapabilitiesPath);
            Assert.Contains("\"skills\":  []", scope);
            Assert.Contains("application/json", scope);
        }
    }

    [Fact]
    public void Every_Plugin_Operation_Names_An_Existing_Record_And_Reads_ModelDir()
    {
        var manifest = PluginManifest.Parse(PluginSeed.DinoV2Json)!;
        Assert.Equal(2, manifest.Version);
        var names = _f.Models.List().Select(m => m.Name).ToHashSet(StringComparer.Ordinal);

        Assert.Equal(4, manifest.Run!.Ops.Count);
        foreach (var op in manifest.Run.Ops)
        {
            Assert.Contains(op.Model, names);
            Assert.Contains("{modelDir}", op.Args);
            // без значения каталога — нераскрытый плейсхолдер, запуск не состоится
            Assert.Null(ConvertLine.Build(op.Args, "in", "out", "", new Dictionary<string, string>
            {
                ["device"] = "auto",
            }, out var unresolved));
            Assert.Equal("{modelDir}", unresolved);
            var line = ConvertLine.Build(op.Args, "in", "out", "", new Dictionary<string, string>
            {
                ["device"] = "auto",
                ["modelDir"] = @"M:\models\models\dinov2\x",
            }, out _);
            Assert.NotNull(line);
            Assert.Equal(@"M:\models\models\dinov2\x", line![3]);
        }
    }

    [Fact]
    public void Script_Never_Downloads_And_Has_No_Braces()
    {
        var script = PluginSeed.DinoV2Script;
        Assert.DoesNotContain("{", script);
        Assert.DoesNotContain("}", script);
        Assert.Contains("HF_HUB_OFFLINE", script);
        Assert.Contains("HF_HOME", script);
        Assert.Contains("local_files_only=True", script);
        // id HuggingFace в from_pretrained больше не уходит — только каталог весов
        Assert.DoesNotContain("from_pretrained(mid", script);
        Assert.Contains("is not installed", script);
    }

    [Fact]
    public void Setup_Caches_Live_Under_The_Packages_Root()
    {
        var service = NewService();
        var root = service.PackagesRoot();
        var env = service.SetupCacheEnv().ToDictionary(e => e.Name, e => e.Value);

        foreach (var key in new[] { "PIP_CACHE_DIR", "TORCH_HOME", "HF_HOME", "TMP", "TEMP" })
        {
            Assert.StartsWith(root, env[key], StringComparison.OrdinalIgnoreCase);
        }
    }

    [Fact]
    public void Run_Operation_Reads_The_Model_Field()
    {
        var manifest = PluginManifest.Parse("""
            { "code": "x.y", "kind": "gateway", "version": 1, "name": "x",
              "actions": [ { "code": "A", "tool": "x_run", "op": "go" } ],
              "run": { "ops": [ { "op": "go", "model": "Some-Model", "args": ["{modelDir}"] },
                                { "op": "plain", "args": ["a"] } ] } }
            """)!;
        Assert.Equal("Some-Model", manifest.Run!.Find("go")!.Model);
        Assert.Equal("", manifest.Run.Find("plain")!.Model);
    }

    [Theory]
    [MemberData(nameof(Records))]
    public void Every_Record_Has_A_Document_In_Five_Languages(string name, string variant,
        long weights, int dim)
    {
        _ = variant;
        _ = weights;
        _ = dim;
        foreach (var lang in Languages)
        {
            var doc = new DocStore(() => "", () => lang).ModelDoc(name);
            Assert.True(doc.Found, $"нет документа {lang} для модели {name}: {doc.Hint}");
            Assert.Equal(lang, doc.Language);
            Assert.Contains(name, doc.Text);
            Assert.Contains("apache-2.0", doc.Text, StringComparison.OrdinalIgnoreCase);
        }
        var ru = new DocStore(() => "", () => "ru").ModelDoc(name).Text;
        Assert.Contains("Требования к железу", ru);
        Assert.Contains("Лицензия", ru);
    }
}
