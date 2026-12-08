using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// The "Magnet" menu: one click each to set up the project, rebuild the test level and make the browser build.
/// Building the level from code keeps it easy to review and to change.
/// </summary>
public static class MagnetMenu
{
    const string CirclePath = "Assets/Art/Sprites/circle.png";
    const string SquarePath = "Assets/Art/Sprites/square.png";
    const string TestLevelPath = "Assets/Scenes/TestLevel.unity";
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

        ImportAsSprite(CirclePath, 256);
        ImportAsSprite(SquarePath, 64);
        Debug.Log("Magnet: project set up (2D, WebGL gzip + fallback, sprites).");
    }

    [MenuItem("Magnet/2. Build Test Level")]
    public static void BuildTestLevel()
    {
        Sprite circle = AssetDatabase.LoadAssetAtPath<Sprite>(CirclePath);
        Sprite square = AssetDatabase.LoadAssetAtPath<Sprite>(SquarePath);
        if (circle == null || square == null)
        {
            Debug.LogError("Magnet: run \"1. Set Up Project\" first, the sprites aren't imported.");
            return;
        }

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Camera that shows the whole test level.
        var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
        var camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 8f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Palette.Background;
        cameraObject.transform.position = new Vector3(1f, 2f, -10f);
        // Everything from the left floor's end to past the goal, and from below the floor to above the bar.
        cameraObject.AddComponent<CameraFit>().SetArea(new Rect(-13.5f, -2f, 29f, 8.5f));

        // Ground: a long floor, a 5-unit gap, then the far floor with the goal.
        Block("Floor left", square, new Vector2(-5.5f, -0.5f), new Vector2(15f, 1f), Palette.Ground);
        Block("Floor right", square, new Vector2(11f, -0.5f), new Vector2(8f, 1f), Palette.Ground);

        // A South bar over the gap: a North player is pulled up to it and can roll along under it.
        // Range 5 reaches the floor at the gap's edge (3.5 below the bar), strong enough there to lift the ball.
        MagnetBlock("Ceiling magnet (South)", square, new Vector2(4.5f, 4.25f), new Vector2(6f, 0.5f), Polarity.South, 5f);

        // A North pad on the floor: a North player hovers about 2 units above it, a South player sticks to it.
        // Short range, so it doesn't reach the start point and push the ball off the edge.
        MagnetBlock("Floor pad (North)", square, new Vector2(-6f, 0.15f), new Vector2(2f, 0.3f), Polarity.North, 2.5f);

        GameObject goal = Block("Goal", square, new Vector2(13f, 1f), new Vector2(1f, 2f), Palette.Goal);
        goal.GetComponent<BoxCollider2D>().isTrigger = true;
        goal.AddComponent<Goal>();

        PlayerController player = Player(circle, new Vector2(-11.5f, 1f));
        new GameObject("HUD").AddComponent<Hud>().SetPlayer(player);

        EditorSceneManager.SaveScene(scene, TestLevelPath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(TestLevelPath, true) };
        Debug.Log($"Magnet: test level built and saved to {TestLevelPath}.");
    }

    [MenuItem("Magnet/3. Build WebGL")]
    public static void BuildWebGL()
    {
        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { TestLevelPath },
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

        // Full-rect meshes let a SpriteRenderer stretch the square to any size without scaling the object.
        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect;
        importer.SetTextureSettings(settings);
        importer.SaveAndReimport();
    }

    /// <summary>A solid rectangle with a collider, sized without scaling the object.</summary>
    static GameObject Block(string name, Sprite square, Vector2 centre, Vector2 size, Color colour)
    {
        var block = new GameObject(name);
        block.transform.position = centre;
        var renderer = block.AddComponent<SpriteRenderer>();
        renderer.sprite = square;
        renderer.drawMode = SpriteDrawMode.Sliced;
        renderer.size = size;
        renderer.color = colour;
        block.AddComponent<BoxCollider2D>().size = size;
        return block;
    }

    static void MagnetBlock(string name, Sprite square, Vector2 centre, Vector2 size, Polarity polarity, float range)
    {
        GameObject block = Block(name, square, centre, size, polarity.Colour());
        var magnet = block.AddComponent<Magnet>();
        var fields = new SerializedObject(magnet);
        fields.FindProperty("polarity").enumValueIndex = (int)polarity;
        fields.FindProperty("range").floatValue = range;
        fields.ApplyModifiedPropertiesWithoutUndo();

        // A faint glow showing how far the magnet reaches.
        var glow = new GameObject("Field");
        glow.transform.SetParent(block.transform, false);
        var renderer = glow.AddComponent<SpriteRenderer>();
        renderer.sprite = square;
        renderer.drawMode = SpriteDrawMode.Sliced;
        renderer.size = size + Vector2.one * (2f * magnet.Range);
        renderer.color = Palette.Field(polarity);
        renderer.sortingOrder = -1;
    }

    static PlayerController Player(Sprite circle, Vector2 start)
    {
        var playerObject = new GameObject("Player");
        playerObject.transform.position = start;
        playerObject.AddComponent<SpriteRenderer>().sprite = circle;
        playerObject.AddComponent<CircleCollider2D>(); // fits the 1-unit sprite: radius 0.5
        var body = playerObject.AddComponent<Rigidbody2D>();
        body.interpolation = RigidbodyInterpolation2D.Interpolate;               // smooth between physics steps
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;       // no tunnelling at high speed
        return playerObject.AddComponent<PlayerController>();
    }
}
