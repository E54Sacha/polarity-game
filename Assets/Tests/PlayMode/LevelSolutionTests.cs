using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

/// <summary>
/// Plays every level with its recorded solution (see <see cref="LevelSolutions"/>) and checks it is finished
/// without dying. If a level change breaks this, either the level or its solution has to be fixed.
/// </summary>
public class LevelSolutionTests
{
    const float TimeLimit = 40f; // seconds of game time; every solution takes well under this

    static int[] AllLevels => Enumerable.Range(1, LevelSolutions.Count).ToArray();

    [SetUp]
    public void SetUp()
    {
        LevelFlow.AutoAdvance = false; // stay on the level so the test can read its result
        Time.timeScale = 2f;           // physics still steps at the same fixed rate, so results don't change
    }

    [TearDown]
    public void TearDown()
    {
        Time.timeScale = 1f;
        LevelFlow.AutoAdvance = true;
    }

    [UnityTest]
    public IEnumerator SolutionFinishesTheLevel([ValueSource(nameof(AllLevels))] int level)
    {
        SceneManager.LoadScene(level - 1); // build index = level number - 1
        yield return null;
        yield return new WaitForFixedUpdate();

        LevelFlow flow = LevelFlow.Current;
        Assert.That(flow, Is.Not.Null, "The scene has no LevelFlow.");
        Assert.That(flow.LevelNumber, Is.EqualTo(level), "Build Settings scenes are out of order.");

        var replay = new ReplayInput(LevelSolutions.For(level));
        PlayerController player = flow.Player;
        player.InputSource = replay;

        // The ball's path, sampled every 0.2 s, to show where a failing solution went wrong.
        var path = new System.Text.StringBuilder();
        float start = Time.time;
        float nextSample = start;
        while (!flow.Completed && flow.Deaths == 0 && Time.time - start < TimeLimit)
        {
            if (Time.time >= nextSample)
            {
                Vector3 p = player.transform.position;
                path.Append($" s{replay.StepIndex + 1}({p.x:F1},{p.y:F1})");
                nextSample += 0.2f;
            }
            yield return null;
        }

        Vector3 at = player.transform.position;
        string where = $"ball at ({at.x:F1}, {at.y:F1}), step {replay.StepIndex + 1} of {LevelSolutions.For(level).Count}, " +
                       $"{Time.time - start:F1} s. Path:{path}";
        Assert.That(flow.Deaths, Is.Zero, $"Level {level}: the ball died; {where}.");
        Assert.That(flow.Completed, Is.True, $"Level {level}: not finished in {TimeLimit} s; {where}.");
    }

    /// <summary>Every level needs its idea: just holding right, never switching, must not finish it.</summary>
    [UnityTest]
    public IEnumerator HoldingRightDoesNotFinishTheLevel([ValueSource(nameof(AllLevels))] int level)
    {
        SceneManager.LoadScene(level - 1);
        yield return null;
        yield return new WaitForFixedUpdate();

        LevelFlow flow = LevelFlow.Current;
        flow.Player.InputSource = new ReplayInput(new[] { ReplayInput.Step.Wait(15f, 1f) });

        float start = Time.time;
        while (!flow.Completed && flow.Deaths == 0 && Time.time - start < 15f)
        {
            yield return null;
        }

        Assert.That(flow.Completed, Is.False, $"Level {level} can be finished without switching colour.");
    }
}
