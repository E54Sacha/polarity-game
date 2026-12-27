using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Builds the title screen: the neon title, a level card per level, the play-data note and credits.</summary>
public static class MenuBuilder
{
    public const string Path = "Assets/Scenes/Menu.unity";

    public static void Build(int levelCount, string[] levelTitles)
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        ArtSet art = Neon.Art;

        // World behind the UI: grid, a blue bar top left and a red bar top right, a red ball under the blue one.
        var visible = new Rect(-12f, -7f, 24f, 14f);
        var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
        var view = cameraObject.AddComponent<Camera>();
        view.orthographic = true;
        view.clearFlags = CameraClearFlags.SolidColor;
        view.backgroundColor = Palette.Background;
        cameraObject.transform.position = new Vector3(0f, 0f, -10f);
        cameraObject.AddComponent<CameraFit>().SetArea(visible);
        cameraObject.AddComponent<AudioListener>();
        Neon.Background(visible);
        Neon.MagnetBlock(Polarity.South, new Vector2(-6.5f, 6.2f), new Vector2(7f, 0.5f), 2.5f, 40f);
        Neon.MagnetBlock(Polarity.North, new Vector2(6.5f, 6.2f), new Vector2(7f, 0.5f), 2.5f, 40f);
        Ball(art, new Vector2(-9.5f, 3.6f));

        Neon.EventSystem();
        Transform canvas = Neon.Canvas("UI").transform;
        Vector2 top = new(0.5f, 1f), bottom = new(0.5f, 0f), centre = new(0.5f, 0.5f);
        Color text = Palette.Ground;
        Color soft = new(text.r, text.g, text.b, 0.7f);

        string red = ColorUtility.ToHtmlStringRGB(Palette.North), blue = ColorUtility.ToHtmlStringRGB(Palette.South);
        Text title = Neon.Text("Title", canvas, $"<color=#{red}>POLA</color><color=#{blue}>RITY</color>", true, 92, text,
            TextAnchor.MiddleCenter, top, new Vector2(0f, -40f), new Vector2(900f, 130f));
        var titleShadow = title.gameObject.AddComponent<Shadow>();
        titleShadow.effectColor = new Color(0f, 0f, 0f, 0.45f);
        titleShadow.effectDistance = new Vector2(0f, -5f);
        Neon.Text("Tagline", canvas, "You can't jump. Switch colour to fly.", false, 24, soft, TextAnchor.MiddleCenter,
            top, new Vector2(0f, -168f), new Vector2(900f, 36f));

        // One card per level.
        var buttons = new Button[levelCount];
        var details = new Text[levelCount];
        const float cardWidth = 150f, gap = 18f;
        float rowWidth = levelCount * cardWidth + (levelCount - 1) * gap;
        for (int i = 0; i < levelCount; i++)
        {
            float x = -rowWidth / 2f + cardWidth / 2f + i * (cardWidth + gap);
            Image card = Neon.ButtonShape($"Level {i + 1}", canvas, text, centre, new Vector2(x, -20f), new Vector2(cardWidth, 150f), "", 1);
            card.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            card.rectTransform.anchoredPosition = new Vector2(x, -20f);
            Object.DestroyImmediate(card.transform.Find("Label").gameObject);

            Neon.Text("Number", card.transform, (i + 1).ToString(), true, 54, text, TextAnchor.MiddleCenter,
                top, new Vector2(0f, -10f), new Vector2(cardWidth, 66f));
            Neon.Text("Name", card.transform, levelTitles[i], false, 16, soft, TextAnchor.UpperCenter,
                top, new Vector2(0f, -78f), new Vector2(cardWidth - 16f, 44f));
            details[i] = Neon.Text("Detail", card.transform, "", true, 15, Palette.Goal, TextAnchor.LowerCenter,
                bottom, new Vector2(0f, 10f), new Vector2(cardWidth, 24f));

            var button = card.gameObject.AddComponent<Button>();
            button.targetGraphic = card;
            ColorBlock colours = button.colors;
            colours.normalColor = Color.white;
            colours.highlightedColor = new Color(1.25f, 1.25f, 1.6f, 1f); // a bit brighter under the mouse
            colours.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f);
            colours.disabledColor = new Color(1f, 1f, 1f, 0.3f);
            button.colors = colours;
            buttons[i] = button;
        }

        Neon.Text("Play hint", canvas, "Click a level, or press Enter", false, 18, new Color(text.r, text.g, text.b, 0.5f),
            TextAnchor.MiddleCenter, centre, new Vector2(0f, -122f), new Vector2(600f, 30f));

        // Play data: what is sent, and a switch to turn it off.
        Neon.Text("Privacy", canvas,
            "To balance the levels, the game sends anonymous play data: level, time, and where the ball fell.\n" +
            "No names, no email, no IP address. A random id is kept in this browser.",
            false, 14, new Color(text.r, text.g, text.b, 0.6f), TextAnchor.LowerLeft, bottom, new Vector2(-120f, 38f), new Vector2(660f, 50f));
        Image dataShape = Neon.ButtonShape("Play data", canvas, soft, bottom, new Vector2(330f, 46f), new Vector2(170f, 38f), "Play data: ON", 15);
        var dataButton = dataShape.gameObject.AddComponent<Button>();
        dataButton.targetGraphic = dataShape;
        Text dataLabel = dataShape.transform.Find("Label").GetComponent<Text>();
        Neon.Text("Credits", canvas, "Sounds: Qvantor (CC0, Freesound)   ·   Font: Exo 2 (SIL OFL)", false, 13,
            new Color(text.r, text.g, text.b, 0.4f), TextAnchor.LowerCenter, bottom, new Vector2(0f, 10f), new Vector2(900f, 22f));

        canvas.gameObject.AddComponent<MenuScreen>().Configure(art, buttons, details, dataButton, dataLabel);
        EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), Path);
    }

    /// <summary>A decorative ball with its halo and symbol.</summary>
    static void Ball(ArtSet art, Vector2 at)
    {
        var ball = new GameObject("Ball");
        ball.transform.position = at;
        var body = ball.AddComponent<SpriteRenderer>();
        body.sprite = Neon.Circle;
        body.color = Palette.North;
        body.sortingOrder = Neon.PlayerOrder;
        SpriteRenderer halo = Neon.Sprite("Halo", ball.transform, art.glow, Vector2.zero, Palette.North, Neon.HaloOrder);
        halo.sharedMaterial = art.glowSprite;
        halo.transform.localScale = Vector3.one * 2.4f;
        halo.gameObject.AddComponent<Pulse>().Configure(0.35f, 0.65f, 2f);
        SpriteRenderer symbol = Neon.Sprite("Symbol", ball.transform, art.plus, Vector2.zero, Color.white, Neon.PlayerSymbolOrder);
        symbol.transform.localScale = Vector3.one * 0.6f;
    }
}
