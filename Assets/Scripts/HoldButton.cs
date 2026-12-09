using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// An on-screen button that reacts the moment a finger goes down (not on release, like a normal button),
/// and stays held while the finger stays on it. Several can be held at once (roll and switch together).
/// Its file must be named HoldButton.cs: Unity finds a component's script by its file name, and a scene
/// saved with a component from a mismatched file loads as "corrupted" in a build.
/// </summary>
[RequireComponent(typeof(Image))]
public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public enum Kind { Left, Right, Switch, Restart, Menu }

    [SerializeField] Kind kind;

    Image image;
    Color idle;
    int fingers;

    public void Configure(Kind buttonKind) => kind = buttonKind;

    void Awake()
    {
        image = GetComponent<Image>();
        idle = image.color;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        fingers++;
        image.color = new Color(idle.r, idle.g, idle.b, Mathf.Min(1f, idle.a * 2.5f));
        switch (kind)
        {
            case Kind.Left: TouchControls.LeftHeld = true; break;
            case Kind.Right: TouchControls.RightHeld = true; break;
            case Kind.Switch: TouchControls.QueueSwitch(); break;
            case Kind.Restart: TouchControls.QueueRestart(); break;
            case Kind.Menu: if (LevelFlow.Current != null) LevelFlow.Current.GoToMenu(); break;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        fingers = Mathf.Max(0, fingers - 1);
        if (fingers > 0) return;
        image.color = idle;
        if (kind == Kind.Left) TouchControls.LeftHeld = false;
        if (kind == Kind.Right) TouchControls.RightHeld = false;
    }

    void OnDisable()
    {
        fingers = 0;
        if (image != null) image.color = idle;
    }
}
