using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// The "Magnet" menu: one click each to set up the project, rebuild the levels and make the browser build.
/// Building the levels from code (see <see cref="Levels"/>) keeps them easy to review and to change.
/// </summary>
public static class MagnetMenu
{
    const string WebGLFolder = "Builds/WebGL";

    [MenuItem("Magnet/1. Set Up Project")]
    public static void SetUpProject()
    {
        PlayerSettings.companyName = "E54Sacha";
        PlayerSettings.productName = "Magnet game";
        EditorSettings.defaultBehaviorMode = EditorBehaviorMode.Mode2D;

        // Gzip files with a JavaScript fallback: work on itch.io and on any plain web server.
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.runInBackground = false;

        ImportAsSprite(LevelBuilder.CirclePath, 256);
        ImportAsSprite(LevelBuilder.SquarePath, 64);
        ImportAsSprite(LevelBuilder.SpikePath, 64);
        Debug.Log("Magnet: project set up (2D, WebGL gzip + fallback, sprites).");
    }

    [MenuItem("Magnet/2. Build Levels")]
    public static void BuildLevels() => Levels.BuildAll();

    [MenuItem("Magnet/3. Build WebGL")]
    public static void BuildWebGL()
    {
        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = Levels.Paths,
            locationPathName = WebGLFolder,
            target = BuildTarget.WebGL,
            options = BuildOptions.None,
        });
        BuildSummary summary = report.summary;
        Debug.Log($"Magnet: WebGL build {summary.result}, {summary.totalSize / (1024 * 1024)} MB, " +
                  $"{summary.totalTime.TotalSeconds:F0} s, {summary.totalErrors} errors, in {WebGLFolder}.");
    }

    static void ImportAsSprite(string path, int pixelsPerUnit)
    {
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = pixelsPerUnit; // so each sprite is 1 world unit wide
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;

        // Full-rect meshes let a SpriteRenderer stretch or tile the sprite to any size without scaling the object.
        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect;
        importer.SetTextureSettings(settings);
        importer.SaveAndReimport();
    }
}
