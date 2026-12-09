/// <summary>What the on-screen buttons (<see cref="HoldButton"/>) are asking for. <see cref="DeviceInput"/> reads it.</summary>
public static class TouchControls
{
    public static bool LeftHeld;
    public static bool RightHeld;
    static bool switchQueued;
    static bool restartQueued;

    public static float Roll => (RightHeld ? 1f : 0f) - (LeftHeld ? 1f : 0f);

    public static void QueueSwitch() => switchQueued = true;
    public static void QueueRestart() => restartQueued = true;

    /// <summary>True once per tap.</summary>
    public static bool ConsumeSwitch()
    {
        bool queued = switchQueued;
        switchQueued = false;
        return queued;
    }

    public static bool ConsumeRestart()
    {
        bool queued = restartQueued;
        restartQueued = false;
        return queued;
    }

    public static void Reset()
    {
        LeftHeld = RightHeld = switchQueued = restartQueued = false;
    }
}
