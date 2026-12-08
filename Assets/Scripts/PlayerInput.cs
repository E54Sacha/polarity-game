using UnityEngine;

/// <summary>
/// Where the player's commands come from. The game uses the keyboard and touch screen; tests swap in a
/// <see cref="ReplayInput"/> that plays a level's solution, so a test can check a level is finishable.
/// </summary>
public interface IPlayerInput
{
    /// <summary>Called once per frame. <paramref name="roll"/> is -1 (left) to 1 (right).</summary>
    void Read(PlayerController player, out float roll, out bool switchPressed, out bool restartPressed);
}

/// <summary>Keyboard, mouse and (until Day 3's buttons) touch zones.</summary>
public class DeviceInput : IPlayerInput
{
    public void Read(PlayerController player, out float roll, out bool switchPressed, out bool restartPressed)
    {
        roll = Input.GetAxisRaw("Horizontal");
        switchPressed = Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0);
        restartPressed = Input.GetKeyDown(KeyCode.R);

        // Touch: hold the left or right third of the screen to roll, tap the middle to switch.
        foreach (Touch touch in Input.touches)
        {
            float x = touch.position.x / Screen.width;
            if (x < 1f / 3f) roll = -1f;
            else if (x > 2f / 3f) roll = 1f;
            else if (touch.phase == TouchPhase.Began) switchPressed = true;
        }
    }
}
