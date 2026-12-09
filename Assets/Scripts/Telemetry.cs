using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>One death in a run, in the shape the portfolio API expects.</summary>
[Serializable]
public class DeathReport
{
    public float x;
    public float y;
    public float t;      // seconds since the level started
    public string cause; // "spikes", "fell"
}

/// <summary>One attempt at one level, sent to the portfolio API (POST /runs). No names, no IP addresses.</summary>
[Serializable]
public class RunReport
{
    public string player;  // random id kept in the browser
    public string build;   // game version, to compare before and after a balance change
    public int level;
    public string outcome; // "complete", "menu" (went back to the menu) or "left" (closed the page)
    public float seconds;
    public int restarts;
    public List<DeathReport> deaths = new();
}

/// <summary>
/// Sends runs to the portfolio API so the levels can be balanced with real data. On the web build the browser
/// sends them (see Plugins/WebGL/Telemetry.jslib), including the run in progress when the page is closed.
/// Nothing is sent from the editor, so testing doesn't pollute the data.
/// </summary>
public static class Telemetry
{
    public const string ApiUrl = "https://portfolio-api-1lil.onrender.com";
    public const string RunsUrl = ApiUrl + "/runs";

    public static bool Enabled => Progress.TelemetryOn && !Application.isEditor;

    /// <summary>The free server sleeps after 15 minutes; the menu wakes it so the first run isn't lost.</summary>
    public static void WakeServer()
    {
        if (!Enabled) return;
#if UNITY_WEBGL && !UNITY_EDITOR
        MagnetWake(ApiUrl + "/health");
#else
        UnityWebRequest.Get(ApiUrl + "/health").SendWebRequest();
#endif
    }

    public static void Send(RunReport run)
    {
        if (!Enabled) return;
        string json = JsonUtility.ToJson(run);
#if UNITY_WEBGL && !UNITY_EDITOR
        MagnetSendRun(RunsUrl, json);
#else
        var request = new UnityWebRequest(RunsUrl, "POST")
        {
            uploadHandler = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(json)),
            downloadHandler = new DownloadHandlerBuffer(),
        };
        request.SetRequestHeader("Content-Type", "text/plain");
        request.SendWebRequest();
#endif
    }

    /// <summary>The run in progress, sent by the browser if the page is closed before it ends. Null clears it.</summary>
    public static void SetPending(RunReport run)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        MagnetSetPendingRun(RunsUrl, run != null && Enabled ? JsonUtility.ToJson(run) : "");
#endif
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] static extern void MagnetSendRun(string url, string json);
    [DllImport("__Internal")] static extern void MagnetSetPendingRun(string url, string json);
    [DllImport("__Internal")] static extern void MagnetWake(string url);
#endif
}
