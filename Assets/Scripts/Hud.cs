using UnityEngine;

/// <summary>Day 1 on-screen help: the controls, the current polarity and how many times the goal was reached.</summary>
public class Hud : MonoBehaviour
{
    [SerializeField] PlayerController player;

    GUIStyle style;
    bool usedTouch;

    public void SetPlayer(PlayerController target) => player = target;

    void OnGUI()
    {
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label) { fontSize = Mathf.Max(14, Screen.height / 40) };
            style.normal.textColor = Palette.Ground;
        }

        // Desktop browsers often claim touch support, so wait for a real touch before showing touch help.
        if (Input.touchCount > 0)
        {
            usedTouch = true;
        }

        string pole = player != null ? player.Polarity.ToString() : "?";
        string help = usedTouch
            ? "Hold left / right to roll · tap the middle to switch"
            : "A / D roll · Space switch · R restart";
        GUI.Label(new Rect(16, 12, Screen.width - 32, 200), $"{help}\nPolarity: {pole} · Goals: {Goal.Reached}", style);
    }
}
