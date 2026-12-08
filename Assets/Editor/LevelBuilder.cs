using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Builds one level scene from code: ground, walls, spikes, magnets, the goal and the player.
/// Coordinates are world units; the ball is 1 unit wide. Ground tops are usually at y = 0.
/// </summary>
public class LevelBuilder
{
    public const string CirclePath = "Assets/Art/Sprites/circle.png";
    public const string SquarePath = "Assets/Art/Sprites/square.png";
    public const string SpikePath = "Assets/Art/Sprites/spike.png";

    /// <summary>Bottom of pits and of the ground blocks.</summary>
    public const float PitFloor = -3f;

    readonly Sprite circle;
    readonly Sprite square;
    readonly Sprite spike;
    readonly Scene scene;
    PlayerController player;

    public LevelBuilder()
    {
        circle = AssetDatabase.LoadAssetAtPath<Sprite>(CirclePath);
        square = AssetDatabase.LoadAssetAtPath<Sprite>(SquarePath);
        spike = AssetDatabase.LoadAssetAtPath<Sprite>(SpikePath);
        if (circle == null || square == null || spike == null)
        {
            throw new System.InvalidOperationException("Run Magnet > 1. Set Up Project first: the sprites aren't imported.");
        }
        scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
    }

    /// <summary>The camera shows this rectangle, whatever the screen's shape.</summary>
    public void Camera(Rect visible)
    {
        var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
        var view = cameraObject.AddComponent<Camera>();
        view.orthographic = true;
        view.clearFlags = CameraClearFlags.SolidColor;
        view.backgroundColor = Palette.Background;
        cameraObject.transform.position = new Vector3(visible.center.x, visible.center.y, -10f);
        cameraObject.AddComponent<CameraFit>().SetArea(visible);
    }

    /// <summary>Solid ground from x0 to x1, with its top at <paramref name="top"/>, down to <paramref name="bottom"/>.</summary>
    public GameObject Ground(float x0, float x1, float top, float bottom = PitFloor - 1f) =>
        Block("Ground", new Vector2((x0 + x1) / 2f, (top + bottom) / 2f), new Vector2(x1 - x0, top - bottom), Palette.Ground);

    /// <summary>A wall from x0 to x1 and from y0 to y1.</summary>
    public GameObject Wall(float x0, float x1, float y0, float y1) =>
        Block("Wall", new Vector2((x0 + x1) / 2f, (y0 + y1) / 2f), new Vector2(x1 - x0, y1 - y0), Palette.Ground);

    /// <summary>A pit from x0 to x1: a floor at <see cref="PitFloor"/> covered in spikes.</summary>
    public void Pit(float x0, float x1)
    {
        Ground(x0, x1, PitFloor);
        Spikes(x0, x1, PitFloor);
    }

    /// <summary>A row of spikes standing on y = <paramref name="baseY"/>.</summary>
    public void Spikes(float x0, float x1, float baseY)
    {
        var row = new GameObject("Spikes");
        row.transform.position = new Vector2((x0 + x1) / 2f, baseY + 0.3f);
        var renderer = row.AddComponent<SpriteRenderer>();
        renderer.sprite = spike;
        // Tiled mode crops tiles rather than shrinking them, so draw whole 1-unit spikes and squash the row.
        row.transform.localScale = new Vector3(1f, 0.6f, 1f);
        renderer.drawMode = SpriteDrawMode.Tiled;
        renderer.size = new Vector2(x1 - x0, 1f);
        renderer.color = Palette.Hazard;
        var hitbox = row.AddComponent<BoxCollider2D>();
        hitbox.isTrigger = true;
        hitbox.size = new Vector2(x1 - x0 - 0.2f, 0.67f); // 0.4 high after the squash: forgiving at the tips and ends
        row.AddComponent<Hazard>();
    }

    /// <summary>A magnet from x0 to x1 and y0 to y1. Range is how far from its surface it reaches.</summary>
    public void Magnet(Polarity polarity, float x0, float x1, float y0, float y1, float range, float strength = 40f)
    {
        Vector2 size = new(x1 - x0, y1 - y0);
        GameObject block = Block($"Magnet ({polarity})", new Vector2((x0 + x1) / 2f, (y0 + y1) / 2f), size, polarity.Colour());
        var magnet = block.AddComponent<Magnet>();
        var fields = new SerializedObject(magnet);
        fields.FindProperty("polarity").enumValueIndex = (int)polarity;
        fields.FindProperty("range").floatValue = range;
        fields.FindProperty("strength").floatValue = strength;
        fields.ApplyModifiedPropertiesWithoutUndo();

        // A faint glow showing how far the magnet reaches.
        var glow = new GameObject("Field");
        glow.transform.SetParent(block.transform, false);
        var renderer = glow.AddComponent<SpriteRenderer>();
        renderer.sprite = square;
        renderer.drawMode = SpriteDrawMode.Sliced;
        renderer.size = size + Vector2.one * (2f * range);
        renderer.color = Palette.Field(polarity);
        renderer.sortingOrder = -1;
    }

    /// <summary>The goal, standing on y = <paramref name="baseY"/> at x.</summary>
    public void Goal(float x, float baseY)
    {
        GameObject goal = Block("Goal", new Vector2(x, baseY + 1f), new Vector2(1f, 2f), Palette.Goal);
        goal.GetComponent<BoxCollider2D>().isTrigger = true;
        goal.AddComponent<Goal>();
    }

    /// <summary>The player, resting on y = <paramref name="baseY"/> at x.</summary>
    public void Player(float x, float baseY, Polarity startPolarity)
    {
        var playerObject = new GameObject("Player");
        playerObject.transform.position = new Vector2(x, baseY + 0.5f);
        playerObject.AddComponent<SpriteRenderer>().sprite = circle;
        playerObject.AddComponent<CircleCollider2D>(); // fits the 1-unit sprite: radius 0.5
        var body = playerObject.AddComponent<Rigidbody2D>();
        body.interpolation = RigidbodyInterpolation2D.Interpolate;         // smooth between physics steps
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous; // no tunnelling at high speed
        player = playerObject.AddComponent<PlayerController>();
        var fields = new SerializedObject(player);
        fields.FindProperty("startPolarity").enumValueIndex = (int)startPolarity;
        fields.ApplyModifiedPropertiesWithoutUndo();
    }

    /// <summary>Adds the level's flow and HUD, saves the scene and returns its path.</summary>
    public string Save(int number, string title, string hint)
    {
        var flow = new GameObject("Level").AddComponent<LevelFlow>();
        flow.Configure(number, title, hint, player);
        new GameObject("HUD").AddComponent<Hud>();

        string path = $"Assets/Scenes/Level{number}.unity";
        EditorSceneManager.SaveScene(scene, path);
        return path;
    }

    /// <summary>A solid rectangle with a collider, sized without scaling the object.</summary>
    GameObject Block(string name, Vector2 centre, Vector2 size, Color colour)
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
}
