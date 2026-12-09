using UnityEngine;

/// <summary>
/// What the browser remembers between visits: unlocked levels, best times, the random player id and whether
/// play data may be sent. PlayerPrefs is stored in the browser (IndexedDB) on WebGL.
/// </summary>
public static class Progress
{
    const string UnlockedKey = "magnet.unlocked";
    const string BestKey = "magnet.best.";
    const string PlayerKey = "magnet.player";
    const string TelemetryKey = "magnet.telemetry";

    /// <summary>The highest level that can be played (level 1 is always open).</summary>
    public static int HighestUnlocked => Mathf.Max(1, PlayerPrefs.GetInt(UnlockedKey, 1));

    public static bool IsUnlocked(int level) => level <= HighestUnlocked;

    /// <summary>Best time in seconds, or a negative number if the level was never finished.</summary>
    public static float BestTime(int level) => PlayerPrefs.GetFloat(BestKey + level, -1f);

    /// <summary>Unlocks the next level and keeps the best time.</summary>
    public static void RecordCompletion(int level, float seconds)
    {
        if (level + 1 > HighestUnlocked) PlayerPrefs.SetInt(UnlockedKey, level + 1);
        float best = BestTime(level);
        if (best < 0f || seconds < best) PlayerPrefs.SetFloat(BestKey + level, seconds);
        PlayerPrefs.Save(); // on WebGL, nothing reaches the browser's storage until Save
    }

    /// <summary>A random id for this browser (32 lowercase hex characters). It says nothing about the player.</summary>
    public static string PlayerId
    {
        get
        {
            string id = PlayerPrefs.GetString(PlayerKey, "");
            if (id.Length != 32)
            {
                id = System.Guid.NewGuid().ToString("N");
                PlayerPrefs.SetString(PlayerKey, id);
                PlayerPrefs.Save();
            }
            return id;
        }
    }

    /// <summary>Whether anonymous play data may be sent. On by default; the menu has a switch.</summary>
    public static bool TelemetryOn
    {
        get => PlayerPrefs.GetInt(TelemetryKey, 1) == 1;
        set
        {
            PlayerPrefs.SetInt(TelemetryKey, value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }

    /// <summary>Forget everything (used by the tests).</summary>
    public static void Clear(int levelCount)
    {
        PlayerPrefs.DeleteKey(UnlockedKey);
        PlayerPrefs.DeleteKey(PlayerKey);
        PlayerPrefs.DeleteKey(TelemetryKey);
        for (int level = 1; level <= levelCount; level++) PlayerPrefs.DeleteKey(BestKey + level);
        PlayerPrefs.Save();
    }
}
