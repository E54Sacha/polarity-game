using System.Collections;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

/// <summary>Progress saving, the run format the portfolio API expects, and the menu.</summary>
public class GameTests
{
    const int Levels = 5;

    [SetUp]
    public void SetUp() => Progress.Clear(Levels);

    [TearDown]
    public void TearDown() => Progress.Clear(Levels);

    [Test]
    public void OnlyLevelOneIsOpenAtFirst()
    {
        Assert.That(Progress.HighestUnlocked, Is.EqualTo(1));
        Assert.That(Progress.IsUnlocked(2), Is.False);
        Assert.That(Progress.BestTime(1), Is.LessThan(0f));
    }

    [Test]
    public void FinishingALevelOpensTheNextAndKeepsTheBestTime()
    {
        Progress.RecordCompletion(1, 20f);
        Progress.RecordCompletion(1, 30f); // slower: best stays 20
        Assert.That(Progress.IsUnlocked(2), Is.True);
        Assert.That(Progress.IsUnlocked(3), Is.False);
        Assert.That(Progress.BestTime(1), Is.EqualTo(20f));

        Progress.RecordCompletion(1, 12f);
        Assert.That(Progress.BestTime(1), Is.EqualTo(12f));
    }

    [Test]
    public void ReplayingAnEarlyLevelDoesNotLockLaterOnes()
    {
        Progress.RecordCompletion(3, 10f);
        Progress.RecordCompletion(1, 10f);
        Assert.That(Progress.HighestUnlocked, Is.EqualTo(4));
    }

    [Test]
    public void PlayerIdIsRandomHexAndStaysTheSame()
    {
        string id = Progress.PlayerId;
        Assert.That(id, Does.Match("^[0-9a-f]{32}$")); // what the API accepts
        Assert.That(Progress.PlayerId, Is.EqualTo(id));
    }

    [Test]
    public void PlayDataIsOnByDefaultAndCanBeTurnedOff()
    {
        Assert.That(Progress.TelemetryOn, Is.True);
        Progress.TelemetryOn = false;
        Assert.That(Progress.TelemetryOn, Is.False);
        Assert.That(Telemetry.Enabled, Is.False);
    }

    [Test]
    public void NothingIsSentFromTheEditor()
    {
        Assert.That(Telemetry.Enabled, Is.False, "Tests and editor play must not pollute the playtest data.");
    }

    [Test]
    public void RunReportHasTheFieldsTheApiExpects()
    {
        var run = new RunReport
        {
            player = Progress.PlayerId, build = "0.3.0", level = 2, outcome = "complete", seconds = 21.5f, restarts = 1,
        };
        run.deaths.Add(new DeathReport { x = 3.2f, y = -2.1f, t = 7.5f, cause = "spikes" });
        string json = JsonUtility.ToJson(run);

        foreach (string field in new[] { "player", "build", "level", "outcome", "seconds", "restarts", "deaths" })
        {
            StringAssert.Contains($"\"{field}\":", json);
        }
        StringAssert.Contains("\"cause\":\"spikes\"", json);
        Assert.That(Regex.IsMatch(json, "\"outcome\":\"(complete|menu|left)\""), Is.True);
    }

    [UnityTest]
    public IEnumerator MenuShowsOnlyUnlockedLevels()
    {
        Progress.RecordCompletion(1, 15f); // levels 1 and 2 open
        LevelFlow.LoadMenu();
        yield return null;
        yield return null; // Start has run

        Button[] cards = System.Array.FindAll(Object.FindObjectsByType<Button>(FindObjectsSortMode.None), b => b.name.StartsWith("Level "));
        Assert.That(cards.Length, Is.EqualTo(Levels));
        foreach (Button card in cards)
        {
            int level = int.Parse(card.name.Substring("Level ".Length));
            Assert.That(card.interactable, Is.EqualTo(level <= 2), $"Level {level}");
        }
        StringAssert.Contains("15.0", GameObject.Find("Level 1/Detail").GetComponent<Text>().text);
    }

    /// <summary>
    /// A component whose class name doesn't match its file name has no script asset, so the scene saves a
    /// reference without a file id ("m_Script: {fileID: 123}"). The editor copes; a web build reports the
    /// scene as corrupted. This happened once with HoldButton, defined inside TouchControls.cs.
    /// </summary>
    [Test]
    public void ScenesOnlyReferenceScriptFiles()
    {
        var noFile = new Regex(@"m_Script: \{fileID: -?\d+\}");
        foreach (string path in System.IO.Directory.GetFiles("Assets/Scenes", "*.unity"))
        {
            string scene = System.IO.File.ReadAllText(path);
            Assert.That(noFile.IsMatch(scene), Is.False,
                $"{path} uses a script whose file name doesn't match its class name.");
        }
    }

    [UnityTest]
    public IEnumerator EveryLevelHasItsUiAndEffects()
    {
        for (int level = 1; level <= Levels; level++)
        {
            LevelFlow.LoadLevel(level);
            yield return null;
            Assert.That(Object.FindFirstObjectByType<LevelUi>(), Is.Not.Null, $"Level {level}: no UI");
            Assert.That(Object.FindFirstObjectByType<Fx>(), Is.Not.Null, $"Level {level}: no effects");
            int buttons = Object.FindObjectsByType<HoldButton>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
            Assert.That(buttons, Is.EqualTo(5), $"Level {level}: Left, Right, Switch, Restart, Menu");
            Assert.That(SceneManager.GetActiveScene().buildIndex, Is.EqualTo(level));
        }
    }
}
