using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// The "Magnet" menu: one click each to set up the project, rebuild the menu and levels, and make the browser build.
/// Building the scenes from code (see <see cref="Levels"/>, <see cref="MenuBuilder"/>) keeps them easy to review.
/// </summary>
public static class MagnetMenu
{
    public const string Version = "0.3.0"; // sent with every run, to compare before and after a balance change
    const string WebGLFolder = "Builds/WebGL";
    const string Sprites = "Assets/Art/Sprites/";

    [MenuItem("Magnet/1. Set Up Project")]
    public static void SetUpProject()
    {
        PlayerSettings.companyName = "E54Sacha";
        PlayerSettings.productName = "Magnet game";
        PlayerSettings.bundleVersion = Version;
        EditorSettings.defaultBehaviorMode = EditorBehaviorMode.Mode2D;

        // Gzip files with a JavaScript fallback: work on itch.io and on any plain web server.
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.runInBackground = false;

        // Pixels per unit make each sprite 1 world unit wide; borders keep rounded corners when stretched.
        ImportAsSprite(Sprites + "circle.png", 256);
        ImportAsSprite(Sprites + "square.png", 64);
        ImportAsSprite(Sprites + "spike.png", 64);
        ImportAsSprite(Sprites + "rounded.png", 64, 16);
        ImportAsSprite(Sprites + "outline.png", 64, 16);
        ImportAsSprite(Sprites + "glowrect.png", 64, 48);
        ImportAsSprite(Sprites + "glow.png", 128);
        ImportAsSprite(Sprites + "ring.png", 64);
        ImportAsSprite(Sprites + "plus.png", 64);
        ImportAsSprite(Sprites + "minus.png", 64);
        ImportAsSprite(Sprites + "grid.png", 64);

        MakeArtSet();
        Debug.Log($"Magnet: project set up (version {Version}, 2D, WebGL gzip + fallback, sprites, art set).");
    }

    [MenuItem("Magnet/2. Build Levels")]
    public static void BuildLevels() => Levels.BuildAll();

    [MenuItem("Magnet/3. Build WebGL")]
    public static void BuildWebGL()
    {
        PlayerSettings.bundleVersion = Version;
        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = Levels.AllScenes,
            locationPathName = WebGLFolder,
            target = BuildTarget.WebGL,
            // A clean build every time: an incremental one once kept stale scene data after the scene order changed.
            options = BuildOptions.CleanBuildCache,
        });
        BuildSummary summary = report.summary;
        Debug.Log($"Magnet: WebGL build {summary.result}, {summary.totalSize / (1024 * 1024)} MB, " +
                  $"{summary.totalTime.TotalSeconds:F0} s, {summary.totalErrors} errors, in {WebGLFolder}.");
    }

    /// <summary>A development build (detailed errors in the browser console), in its own folder.</summary>
    [MenuItem("Magnet/4. Build WebGL (development)")]
    public static void BuildWebGLDevelopment()
    {
        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = Levels.AllScenes,
            locationPathName = WebGLFolder + "-dev",
            target = BuildTarget.WebGL,
            options = BuildOptions.Development | BuildOptions.CleanBuildCache,
        });
        Debug.Log($"Magnet: WebGL build {report.summary.result} (development), {report.summary.totalErrors} errors, in {WebGLFolder}-dev.");
    }

    /// <summary>The asset every runtime script uses for sprites, materials, fonts and sounds.</summary>
    static void MakeArtSet()
    {
        var art = AssetDatabase.LoadAssetAtPath<ArtSet>(Neon.ArtSetPath);
        if (art == null)
        {
            art = ScriptableObject.CreateInstance<ArtSet>();
            AssetDatabase.CreateAsset(art, Neon.ArtSetPath);
        }

        art.glow = Load<Sprite>(Sprites + "glow.png");
        art.glowRect = Load<Sprite>(Sprites + "glowrect.png");
        art.ring = Load<Sprite>(Sprites + "ring.png");
        art.plus = Load<Sprite>(Sprites + "plus.png");
        art.minus = Load<Sprite>(Sprites + "minus.png");
        art.rounded = Load<Sprite>(Sprites + "rounded.png");
        art.outline = Load<Sprite>(Sprites + "outline.png");
        art.glowSprite = AdditiveMaterial("Assets/Art/GlowSprite.mat", null);
        art.glowParticle = AdditiveMaterial("Assets/Art/GlowParticle.mat", Load<Texture2D>(Sprites + "glow.png"));
        art.regular = Load<Font>("Assets/Art/Fonts/Exo2-SemiBold.ttf");
        art.bold = Load<Font>("Assets/Art/Fonts/Exo2-ExtraBold.ttf");
        art.switchSound = Load<AudioClip>("Assets/Audio/switch.mp3");
        art.deathSound = Load<AudioClip>("Assets/Audio/death.mp3");
        art.goalSound = Load<AudioClip>("Assets/Audio/goal.mp3");
        art.winSound = Load<AudioClip>("Assets/Audio/win.mp3");
        art.clickSound = Load<AudioClip>("Assets/Audio/click.mp3");
        EditorUtility.SetDirty(art);
        AssetDatabase.SaveAssets();
    }

    /// <summary>Additive blending: colours add up on the dark background, which reads as glowing light.</summary>
    static Material AdditiveMaterial(string path, Texture texture)
    {
        Shader shader = Shader.Find("Legacy Shaders/Particles/Additive");
        if (shader == null)
        {
            Debug.LogWarning("Magnet: additive particle shader not found, glow falls back to normal blending.");
            shader = Shader.Find("Sprites/Default");
        }
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }
        material.shader = shader;
        material.mainTexture = texture;
        if (material.HasProperty("_TintColor")) material.SetColor("_TintColor", new Color(0.5f, 0.5f, 0.5f, 0.5f)); // neutral
        EditorUtility.SetDirty(material);
        return material;
    }

    static T Load<T>(string path) where T : Object
    {
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset == null) Debug.LogError($"Magnet: missing {path}");
        return asset;
    }

    static void ImportAsSprite(string path, int pixelsPerUnit, int border = 0)
    {
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = pixelsPerUnit;
        importer.spriteBorder = Vector4.one * border;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.wrapMode = TextureWrapMode.Clamp;

        // Full-rect meshes let a SpriteRenderer stretch or tile the sprite to any size without scaling the object.
        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect;
        importer.SetTextureSettings(settings);
        importer.SaveAndReimport();
    }
}
