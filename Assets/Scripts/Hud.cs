using UnityEngine;

/// <summary>On-screen text until Day 3's menu: the level, its hint, the controls and the end-of-level message.</summary>
public class Hud : MonoBehaviour
{
    GUIStyle style;
    GUIStyle bigStyle;
    bool usedTouch;

    void OnGUI()
    {
        LevelFlow level = LevelFlow.Current;
        if (level == null) return;

        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label) { fontSize = Mathf.Max(14, Screen.height / 38), wordWrap = true };
            style.normal.textColor = Palette.Ground;
            bigStyle = new GUIStyle(style) { fontSize = Mathf.Max(28, Screen.height / 12), alignment = TextAnchor.MiddleCenter };
            bigStyle.normal.textColor = Palette.Goal;
        }

        // Desktop browsers often claim touch support, so wait for a real touch before showing touch help.
        if (Input.touchCount > 0) usedTouch = true;
        string controls = usedTouch
            ? "Hold left / right to roll · tap the middle to switch"
            : "A / D roll · Space switch · R restart";

        string text = $"Level {level.LevelNumber}/{LevelFlow.LevelCount}: {level.Title}\n{level.Hint}\n<size=80%>{controls}</size>";
        style.richText = true;
        GUI.Label(new Rect(16, 12, Screen.width - 32, Screen.height / 3f), text, style);

        if (level.Completed)
        {
            string done = level.IsLastLevel ? "You finished all the levels!" : "Level complete!";
            GUI.Label(new Rect(0, 0, Screen.width, Screen.height), done, bigStyle);
        }
    }
}
