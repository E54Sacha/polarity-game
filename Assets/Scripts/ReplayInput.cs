using System.Collections.Generic;

/// <summary>
/// Plays a list of steps instead of reading the keyboard: "roll right until x &gt; 6.6", "switch", "wait 1 s".
/// Steps end on a position or a time, not on frame counts, so the same solution works at any frame rate.
/// </summary>
public class ReplayInput : IPlayerInput
{
    public readonly struct Step
    {
        public readonly float Roll;
        public readonly bool Switch;
        public readonly float Seconds;   // >= 0: the step lasts this long
        public readonly float UntilX;    // used when Seconds < 0
        public readonly bool Rightwards; // true: until x > UntilX, false: until x < UntilX

        Step(float roll, bool switchAtStart, float seconds, float untilX, bool rightwards)
        {
            Roll = roll;
            Switch = switchAtStart;
            Seconds = seconds;
            UntilX = untilX;
            Rightwards = rightwards;
        }

        /// <summary>Switch polarity once, then go straight to the next step.</summary>
        public static Step Flip() => new(0f, true, 0f, 0f, true);

        /// <summary>Do nothing (or keep rolling) for a while.</summary>
        public static Step Wait(float seconds, float roll = 0f) => new(roll, false, seconds, 0f, true);

        /// <summary>Roll right until the ball's centre passes x.</summary>
        public static Step RightTo(float x) => new(1f, false, -1f, x, true);

        /// <summary>Roll left until the ball's centre passes x.</summary>
        public static Step LeftTo(float x) => new(-1f, false, -1f, x, false);

        public bool IsDone(PlayerController player, float elapsed)
        {
            if (Seconds >= 0f) return elapsed >= Seconds;
            float x = player.transform.position.x;
            return Rightwards ? x > UntilX : x < UntilX;
        }
    }

    readonly IReadOnlyList<Step> steps;
    int index;
    bool started;
    float startedAt;

    public ReplayInput(IReadOnlyList<Step> steps) => this.steps = steps;

    public bool Finished => index >= steps.Count;

    /// <summary>The step being played (0-based), to say where a failing solution went wrong.</summary>
    public int StepIndex => index;

    public void Read(PlayerController player, out float roll, out bool switchPressed, out bool restartPressed)
    {
        roll = 0f;
        switchPressed = false;
        restartPressed = false;

        float now = UnityEngine.Time.time;
        while (index < steps.Count)
        {
            Step step = steps[index];
            if (!started)
            {
                started = true;
                startedAt = now;
                switchPressed |= step.Switch;
            }

            if (step.IsDone(player, now - startedAt))
            {
                index++;
                started = false;
                continue;
            }

            roll = step.Roll;
            return;
        }
    }
}
