using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// The neon look, shared by the level and menu builders: solid blocks with a light outline, glowing magnets
/// with + / − symbols and moving field rings, a faint grid, and UI pieces (canvas, text, buttons).
/// Glow is faked with soft sprites drawn with additive blending (the built-in pipeline has no bloom).
/// </summary>
public static class Neon
{
    public const string ArtSetPath = "Assets/Art/ArtSet.asset";
    public const string SquarePath = "Assets/Art/Sprites/square.png";
    public const string CirclePath = "Assets/Art/Sprites/circle.png";
    public const string SpikePath = "Assets/Art/Sprites/spike.png";
    public const string GridPath = "Assets/Art/Sprites/grid.png";

    // Drawing order, back to front.
    public const int GridOrder = -10, FieldOrder = -6, RingOrder = -5, GlowOrder = -3, BlockOrder = 0,
        OutlineOrder = 1, SymbolOrder = 2, HaloOrder = 4, PlayerOrder = 5, PlayerSymbolOrder = 6;

    public static ArtSet Art => Load<ArtSet>(ArtSetPath);
    public static Sprite Square => Load<Sprite>(SquarePath);
    public static Sprite Circle => Load<Sprite>(CirclePath);
    public static Sprite Spike => Load<Sprite>(SpikePath);
    public static Sprite Grid => Load<Sprite>(GridPath);

    static T Load<T>(string path) where T : Object
    {
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset == null) throw new System.InvalidOperationException($"Missing {path}: run Magnet > 1. Set Up Project first.");
        return asset;
    }

    // ---------- World ----------

    public static SpriteRenderer Sprite(string name, Transform parent, Sprite sprite, Vector2 localPosition, Color colour, int order)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPosition;
        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = colour;
        renderer.sortingOrder = order;
        return renderer;
    }

    /// <summary>A stretched sprite (rounded, outline, glow) of the given size, without scaling the object.</summary>
    public static SpriteRenderer Sliced(string name, Transform parent, Sprite sprite, Vector2 size, Color colour, int order, bool additive = false)
    {
        SpriteRenderer renderer = Sprite(name, parent, sprite, Vector2.zero, colour, order);
        renderer.drawMode = SpriteDrawMode.Sliced;
        renderer.size = size;
        if (additive) renderer.sharedMaterial = Art.glowSprite;
        return renderer;
    }

    /// <summary>A faint grid over the whole visible area.</summary>
    public static void Background(Rect area)
    {
        var grid = new GameObject("Background grid");
        grid.transform.position = new Vector3(Mathf.Floor(area.center.x), Mathf.Floor(area.center.y), 0f);
        var renderer = grid.AddComponent<SpriteRenderer>();
        renderer.sprite = Grid;
        renderer.drawMode = SpriteDrawMode.Tiled;
        renderer.size = new Vector2(Mathf.Ceil(area.width) + 20f, Mathf.Ceil(area.height) + 20f); // covers wide screens too
        renderer.color = new Color(1f, 1f, 1f, 0.045f);
        renderer.sortingOrder = GridOrder;
    }

    /// <summary>Solid ground or wall: dark inside, light outline.</summary>
    public static GameObject SolidBlock(string name, Vector2 centre, Vector2 size)
    {
        var block = new GameObject(name);
        block.transform.position = centre;
        Sliced("Fill", block.transform, Art.rounded, size, Palette.Panel, BlockOrder);
        Sliced("Outline", block.transform, Art.outline, size, new Color(Palette.Ground.r, Palette.Ground.g, Palette.Ground.b, 0.85f), OutlineOrder);
        block.AddComponent<BoxCollider2D>().size = size;
        return block;
    }

    /// <summary>A magnet block: glowing fill in its colour, + or − symbols, its field and moving rings.</summary>
    public static GameObject MagnetBlock(Polarity polarity, Vector2 centre, Vector2 size, float range, float strength)
    {
        var block = new GameObject($"Magnet ({polarity})");
        block.transform.position = centre;
        Color colour = polarity.Colour();

        // The field: a very faint area showing how far the magnet reaches.
        Color field = colour;
        field.a = 0.05f;
        Sliced("Field", block.transform, Art.rounded, size + Vector2.one * (2f * range), field, FieldOrder);

        // Glow around the magnet, breathing.
        Color glowColour = colour;
        glowColour.a = 0.6f;
        SpriteRenderer glow = Sliced("Glow", block.transform, Art.glowRect, size + Vector2.one * 1.5f, glowColour, GlowOrder, additive: true);
        glow.gameObject.AddComponent<Pulse>().Configure(0.4f, 0.75f, 2f);

        Sliced("Fill", block.transform, Art.rounded, size, colour, BlockOrder);
        Symbols(block.transform, polarity, size);

        var magnet = block.AddComponent<Magnet>();
        var fields = new SerializedObject(magnet);
        fields.FindProperty("polarity").enumValueIndex = (int)polarity;
        fields.FindProperty("range").floatValue = range;
        fields.FindProperty("strength").floatValue = strength;
        fields.ApplyModifiedPropertiesWithoutUndo();
        block.AddComponent<BoxCollider2D>().size = size;

        // Three rings travelling through the field: inward when it pulls the ball, outward when it pushes.
        var rings = new SpriteRenderer[3];
        for (int i = 0; i < rings.Length; i++)
        {
            rings[i] = Sliced($"Ring {i + 1}", block.transform, Art.outline, size, Color.clear, RingOrder);
        }
        block.AddComponent<FieldPulse>().Configure(magnet, rings, size);
        return block;
    }

    /// <summary>+ or − marks spread along the magnet's long side.</summary>
    static void Symbols(Transform parent, Polarity polarity, Vector2 size)
    {
        bool wide = size.x >= size.y;
        float length = wide ? size.x : size.y;
        float thickness = wide ? size.y : size.x;
        float scale = Mathf.Min(thickness * 0.85f, 0.7f);
        int count = Mathf.Max(1, Mathf.FloorToInt(length / 1.4f));
        for (int i = 0; i < count; i++)
        {
            float along = (i + 0.5f) / count * length - length / 2f;
            Vector2 at = wide ? new Vector2(along, 0f) : new Vector2(0f, along);
            SpriteRenderer mark = Sprite("Symbol", parent, Art.Symbol(polarity), at, new Color(1f, 1f, 1f, 0.9f), SymbolOrder);
            mark.transform.localScale = Vector3.one * scale;
        }
    }

    // ---------- UI ----------

    public static Canvas Canvas(string name)
    {
        var go = new GameObject(name);
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(960f, 600f); // the itch.io player size
        scaler.matchWidthOrHeight = 0.5f;
        go.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    public static void EventSystem()
    {
        var go = new GameObject("EventSystem");
        go.AddComponent<EventSystem>();
        go.AddComponent<StandaloneInputModule>();
    }

    /// <summary>Puts a UI element at <paramref name="position"/> from its anchor (0,0 = bottom-left, 1,1 = top-right).</summary>
    public static RectTransform Place(GameObject go, Transform parent, Vector2 anchor, Vector2 position, Vector2 size)
    {
        var rect = go.GetComponent<RectTransform>(); // every caller creates the object with a RectTransform
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = anchor;
        rect.pivot = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    public static Text Text(string name, Transform parent, string text, bool bold, int size, Color colour, TextAnchor alignment,
        Vector2 anchor, Vector2 position, Vector2 boxSize)
    {
        var go = new GameObject(name, typeof(RectTransform));
        Place(go, parent, anchor, position, boxSize);
        var label = go.AddComponent<Text>();
        label.text = text;
        label.font = bold ? Art.bold : Art.regular;
        label.fontSize = size;
        label.color = colour;
        label.alignment = alignment;
        label.supportRichText = true;
        label.horizontalOverflow = HorizontalWrapMode.Wrap;
        label.verticalOverflow = VerticalWrapMode.Overflow;
        label.raycastTarget = false;
        return label;
    }

    /// <summary>A neon button: dark rounded inside, coloured outline, a label.</summary>
    public static Image ButtonShape(string name, Transform parent, Color outline, Vector2 anchor, Vector2 position, Vector2 size,
        string label, int labelSize, bool round = false)
    {
        var go = new GameObject(name, typeof(RectTransform));
        Place(go, parent, anchor, position, size);
        var fill = go.AddComponent<Image>();
        fill.sprite = round ? Circle : Art.rounded;
        fill.type = round ? Image.Type.Simple : Image.Type.Sliced;
        fill.color = new Color(Palette.Panel.r, Palette.Panel.g, Palette.Panel.b, 0.75f);

        var edge = new GameObject("Outline", typeof(RectTransform));
        var edgeRect = Place(edge, go.transform, Vector2.zero, Vector2.zero, Vector2.zero);
        edgeRect.anchorMin = Vector2.zero;
        edgeRect.anchorMax = Vector2.one;
        edgeRect.sizeDelta = Vector2.zero;
        var edgeImage = edge.AddComponent<Image>();
        edgeImage.sprite = round ? Art.ring : Art.outline;
        edgeImage.type = round ? Image.Type.Simple : Image.Type.Sliced;
        edgeImage.color = outline;
        edgeImage.raycastTarget = false;

        Text text = Text("Label", go.transform, label, true, labelSize, outline, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), Vector2.zero, size);
        text.rectTransform.anchorMin = Vector2.zero;
        text.rectTransform.anchorMax = Vector2.one;
        text.rectTransform.sizeDelta = Vector2.zero;
        return fill;
    }
}
