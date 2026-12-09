using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Builds one level scene from code: ground, walls, spikes, magnets, the goal, the player, the UI and effects.
/// Coordinates are world units; the ball is 1 unit wide. Ground tops are usually at y = 0.
/// The look comes from <see cref="Neon"/>.
/// </summary>
public class LevelBuilder
{
    /// <summary>Bottom of pits and of the ground blocks.</summary>
    public const float PitFloor = -3f;

    readonly Scene scene;
    readonly ArtSet art;
    PlayerController player;
    Transform goal;

    public LevelBuilder()
    {
        art = Neon.Art;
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
        cameraObject.AddComponent<AudioListener>();
        Neon.Background(visible);
    }

    /// <summary>Solid ground from x0 to x1, with its top at <paramref name="top"/>, down to <paramref name="bottom"/>.</summary>
    public GameObject Ground(float x0, float x1, float top, float bottom = PitFloor - 1f) =>
        Neon.SolidBlock("Ground", new Vector2((x0 + x1) / 2f, (top + bottom) / 2f), new Vector2(x1 - x0, top - bottom));

    /// <summary>A wall from x0 to x1 and from y0 to y1.</summary>
    public GameObject Wall(float x0, float x1, float y0, float y1) =>
        Neon.SolidBlock("Wall", new Vector2((x0 + x1) / 2f, (y0 + y1) / 2f), new Vector2(x1 - x0, y1 - y0));

    /// <summary>A pit from x0 to x1: a floor at <see cref="PitFloor"/> covered in spikes.</summary>
    public void Pit(float x0, float x1)
    {
        Ground(x0, x1, PitFloor);
        Spikes(x0, x1, PitFloor);
    }

    /// <summary>A row of glowing spikes standing on y = <paramref name="baseY"/>.</summary>
    public void Spikes(float x0, float x1, float baseY)
    {
        var row = new GameObject("Spikes");
        row.transform.position = new Vector2((x0 + x1) / 2f, baseY + 0.3f);

        Color glow = Palette.Hazard;
        glow.a = 0.45f;
        SpriteRenderer halo = Neon.Sliced("Glow", row.transform, art.glowRect, new Vector2(x1 - x0 + 0.6f, 1.4f), glow, Neon.GlowOrder, additive: true);
        halo.gameObject.AddComponent<Pulse>().Configure(0.3f, 0.55f, 3f);

        // Tiled mode crops tiles rather than shrinking them, so draw whole 1-unit spikes and squash them.
        SpriteRenderer spikes = Neon.Sprite("Spikes", row.transform, Neon.Spike, Vector2.zero, Palette.Hazard, Neon.BlockOrder);
        spikes.transform.localScale = new Vector3(1f, 0.6f, 1f);
        spikes.drawMode = SpriteDrawMode.Tiled;
        spikes.size = new Vector2(x1 - x0, 1f);

        var hitbox = row.AddComponent<BoxCollider2D>();
        hitbox.isTrigger = true;
        hitbox.size = new Vector2(x1 - x0 - 0.2f, 0.4f); // a little forgiving at the tips and ends
        row.AddComponent<Hazard>();
    }

    /// <summary>A magnet from x0 to x1 and y0 to y1. Range is how far from its surface it reaches.</summary>
    public void Magnet(Polarity polarity, float x0, float x1, float y0, float y1, float range, float strength = 40f) =>
        Neon.MagnetBlock(polarity, new Vector2((x0 + x1) / 2f, (y0 + y1) / 2f), new Vector2(x1 - x0, y1 - y0), range, strength);

    /// <summary>The goal, a glowing gate standing on y = <paramref name="baseY"/> at x.</summary>
    public void Goal(float x, float baseY)
    {
        var gate = new GameObject("Goal");
        gate.transform.position = new Vector2(x, baseY + 1f);
        Vector2 size = new(1f, 2f);
        Color glow = Palette.Goal;
        glow.a = 0.6f;
        SpriteRenderer halo = Neon.Sliced("Glow", gate.transform, art.glowRect, size + Vector2.one * 1.6f, glow, Neon.GlowOrder, additive: true);
        halo.gameObject.AddComponent<Pulse>().Configure(0.35f, 0.8f, 2.5f);
        Color inside = Palette.Goal;
        inside.a = 0.25f;
        Neon.Sliced("Fill", gate.transform, art.rounded, size, inside, Neon.BlockOrder);
        Neon.Sliced("Outline", gate.transform, art.outline, size, Palette.Goal, Neon.OutlineOrder);

        var trigger = gate.AddComponent<BoxCollider2D>();
        trigger.size = size;
        trigger.isTrigger = true;
        gate.AddComponent<Goal>();
        goal = gate.transform;
    }

    /// <summary>The player, resting on y = <paramref name="baseY"/> at x.</summary>
    public void Player(float x, float baseY, Polarity startPolarity)
    {
        var playerObject = new GameObject("Player");
        playerObject.transform.position = new Vector2(x, baseY + 0.5f);
        var ball = playerObject.AddComponent<SpriteRenderer>();
        ball.sprite = Neon.Circle;
        ball.sortingOrder = Neon.PlayerOrder;
        playerObject.AddComponent<CircleCollider2D>(); // fits the 1-unit sprite: radius 0.5
        var body = playerObject.AddComponent<Rigidbody2D>();
        body.interpolation = RigidbodyInterpolation2D.Interpolate;         // smooth between physics steps
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous; // no tunnelling at high speed
        player = playerObject.AddComponent<PlayerController>();
        var fields = new SerializedObject(player);
        fields.FindProperty("startPolarity").enumValueIndex = (int)startPolarity;
        fields.ApplyModifiedPropertiesWithoutUndo();

        SpriteRenderer halo = Neon.Sprite("Halo", playerObject.transform, art.glow, Vector2.zero, Color.white, Neon.HaloOrder);
        halo.sharedMaterial = art.glowSprite;
        SpriteRenderer symbol = Neon.Sprite("Symbol", playerObject.transform, art.Symbol(startPolarity), Vector2.zero, Color.white, Neon.PlayerSymbolOrder);
        symbol.transform.localScale = Vector3.one * 0.6f;
        playerObject.AddComponent<PlayerLook>().Configure(art, halo, symbol);
    }

    /// <summary>Adds the level's flow, UI and effects, saves the scene and returns its path.</summary>
    public string Save(int number, string title, string hint)
    {
        var flow = new GameObject("Level").AddComponent<LevelFlow>();
        flow.Configure(number, title, hint, player);
        new GameObject("Effects").AddComponent<Fx>().Configure(art, goal);
        BuildUi();

        string path = $"Assets/Scenes/Level{number}.unity";
        EditorSceneManager.SaveScene(scene, path);
        return path;
    }

    void BuildUi()
    {
        Neon.EventSystem();
        Transform canvas = Neon.Canvas("UI").transform;
        Color text = Palette.Ground;
        Color soft = new(text.r, text.g, text.b, 0.75f);
        Vector2 topLeft = new(0f, 1f), topRight = new(1f, 1f), bottomLeft = Vector2.zero, bottomRight = new(1f, 0f);

        Text title = Neon.Text("Title", canvas, "", true, 28, text, TextAnchor.UpperLeft, topLeft, new Vector2(20f, -14f), new Vector2(620f, 40f));
        Text hint = Neon.Text("Hint", canvas, "", false, 19, soft, TextAnchor.UpperLeft, topLeft, new Vector2(20f, -52f), new Vector2(620f, 60f));

        Neon.ButtonShape("Menu", canvas, soft, topRight, new Vector2(-16f, -16f), new Vector2(100f, 42f), "Menu", 18)
            .gameObject.AddComponent<HoldButton>().Configure(HoldButton.Kind.Menu);
        Neon.ButtonShape("Restart", canvas, soft, topRight, new Vector2(-126f, -16f), new Vector2(110f, 42f), "Restart", 18)
            .gameObject.AddComponent<HoldButton>().Configure(HoldButton.Kind.Restart);

        Text keyboard = Neon.Text("Keyboard help", canvas,
            "A / D  roll     Space  switch     R  restart     Esc  menu", false, 17,
            new Color(text.r, text.g, text.b, 0.55f), TextAnchor.LowerCenter, new Vector2(0.5f, 0f), new Vector2(0f, 12f), new Vector2(900f, 30f));

        // Touch buttons: roll with the left thumb, switch with the right.
        var touch = new GameObject("Touch buttons", typeof(RectTransform));
        RectTransform touchRect = Neon.Place(touch, canvas, Vector2.zero, Vector2.zero, Vector2.zero);
        touchRect.anchorMax = Vector2.one;
        Neon.ButtonShape("Left", touch.transform, soft, bottomLeft, new Vector2(24f, 24f), new Vector2(120f, 120f), "<", 52, round: true)
            .gameObject.AddComponent<HoldButton>().Configure(HoldButton.Kind.Left);
        Neon.ButtonShape("Right", touch.transform, soft, bottomLeft, new Vector2(160f, 24f), new Vector2(120f, 120f), ">", 52, round: true)
            .gameObject.AddComponent<HoldButton>().Configure(HoldButton.Kind.Right);
        Neon.ButtonShape("Switch", touch.transform, Palette.Goal, bottomRight, new Vector2(-24f, 24f), new Vector2(150f, 150f), "SWITCH", 24, round: true)
            .gameObject.AddComponent<HoldButton>().Configure(HoldButton.Kind.Switch);

        Text banner = Neon.Text("Banner", canvas, "", true, 64, Palette.Goal, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(900f, 120f));
        var glow = banner.gameObject.AddComponent<Outline>();
        glow.effectColor = new Color(Palette.Goal.r, Palette.Goal.g, Palette.Goal.b, 0.35f);
        glow.effectDistance = new Vector2(3f, -3f);

        canvas.gameObject.AddComponent<LevelUi>().Configure(title, hint, keyboard, banner, touch);
    }
}
