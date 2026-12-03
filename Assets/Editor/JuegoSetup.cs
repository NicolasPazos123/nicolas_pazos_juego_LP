using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Configura los sprites al importarlos (pixel art, sin borroso).
public class SpriteImportSettings : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if (!assetPath.Contains("Resources/Sprites")) return;
        var ti = (TextureImporter)assetImporter;
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.filterMode = FilterMode.Point;
        ti.mipmapEnabled = false;
        ti.alphaIsTransparency = true;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.spritePixelsPerUnit = assetPath.Contains("tile_") ? 18 : 100;
    }
}

// Crea la escena automaticamente y agrega el menu "Juego" para generar el ejecutable.
[InitializeOnLoad]
public static class JuegoSetup
{
    const string ScenePath = "Assets/Scenes/Juego.unity";
    const string GameName = "nicolas_pazos_juego_LP";

    static JuegoSetup()
    {
        EditorApplication.delayCall += AutoSetup;
    }

    static void AutoSetup()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        // Si los sprites se importaron antes de compilar este script, se reimportan con la configuracion correcta
        if (AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/Sprites/tile_0002.png") == null)
            AssetDatabase.ImportAsset("Assets/Resources/Sprites",
                ImportAssetOptions.ForceUpdate | ImportAssetOptions.ImportRecursive);
        CrearEscena();
        if (string.IsNullOrEmpty(EditorSceneManager.GetActiveScene().path))
            EditorSceneManager.OpenScene(ScenePath);
    }

    [MenuItem("Juego/1. Crear escena")]
    public static void CrearEscena()
    {
        if (!File.Exists(ScenePath))
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            new GameObject("Nivel").AddComponent<LevelBuilder>();
            Directory.CreateDirectory("Assets/Scenes");
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();
        }
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
    }

    [MenuItem("Juego/2. Generar ejecutable (Windows .exe)")]
    public static void BuildWindows()
    {
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64))
        {
            EditorUtility.DisplayDialog("Falta el modulo de Windows",
                "Tu Unity no tiene 'Windows Build Support (Mono)'.\n\n" +
                "Unity Hub -> Installs -> (engranaje de tu version) -> Add modules -> " +
                "marca 'Windows Build Support (Mono)' -> Install. Luego vuelve a usar este menu.\n\n" +
                "Mientras tanto puedes usar 'Juego/3. Generar app de Mac'.", "OK");
            return;
        }
        Build(BuildTarget.StandaloneWindows64, "Build/Windows/" + GameName + ".exe");
    }

    [MenuItem("Juego/3. Generar app de Mac")]
    public static void BuildMac()
    {
        Build(BuildTarget.StandaloneOSX, "Build/Mac/" + GameName + ".app");
    }

    static void Build(BuildTarget target, string path)
    {
        CrearEscena();
        EditorSceneManager.SaveOpenScenes();
        PlayerSettings.productName = GameName;
        PlayerSettings.companyName = "UEES";
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.resizableWindow = true;

        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = path,
            target = target,
            options = BuildOptions.None
        });

        if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
        {
            EditorUtility.RevealInFinder(Path.GetDirectoryName(Path.GetFullPath(path)));
            EditorUtility.DisplayDialog("Listo", "Ejecutable generado en:\n" + Path.GetFullPath(path) +
                "\n\nComprime la carpeta completa (clic derecho -> Comprimir) para entregarla.", "OK");
        }
        else
        {
            EditorUtility.DisplayDialog("Error", "El build fallo. Revisa la Console.", "OK");
        }
    }
}
