using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Where the player's commands come from. The game uses the keyboard and touch screen; tests swap in a
/// <see cref="ReplayInput"/> that plays a level's solution, so a test can check a level is finishable.
/// </summary>
public interface IPlayerInput
{
    /// <summary>Called once per frame. <paramref name="roll"/> is -1 (left) to 1 (right).</summary>
    void Read(PlayerController player, out float roll, out bool switchPressed, out bool restartPressed);
}

/// <summary>Keyboard, mouse and the on-screen touch buttons.</summary>
public class DeviceInput : IPlayerInput
{
    public void Read(PlayerController player, out float roll, out bool switchPressed, out bool restartPressed)
    {
        roll = Mathf.Clamp(Input.GetAxisRaw("Horizontal") + TouchControls.Roll, -1f, 1f);

        // A mouse click switches too, unless it's on a button (Menu, Restart).
        bool clickOnGame = Input.GetMouseButtonDown(0) &&
                           (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject());
        // "|" (not "||") so the queued tap is always consumed, even when Space is pressed in the same frame.
        switchPressed = Input.GetKeyDown(KeyCode.Space) | clickOnGame | TouchControls.ConsumeSwitch();
        restartPressed = Input.GetKeyDown(KeyCode.R) | TouchControls.ConsumeRestart();
    }
}
