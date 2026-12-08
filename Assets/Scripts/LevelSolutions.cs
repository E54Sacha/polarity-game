using System.Collections.Generic;
using S = ReplayInput.Step;

/// <summary>
/// One way to finish each level, as replay steps. The play-mode tests run them to prove every level can be
/// finished; when a level changes, its solution must still work (or be updated on purpose).
/// </summary>
public static class LevelSolutions
{
    static readonly Dictionary<int, S[]> Solutions = new()
    {
        // 1. Opposites attract: lifted by the blue bar, roll along it, let go over the far floor.
        [1] = new[] { S.RightTo(6.6f), S.Flip(), S.Wait(0.6f, 1f), S.RightTo(13f) },

        // 2. Same colours push: blue onto the red pad, switch to bounce up onto the step; again on the step.
        [2] = new[]
        {
            S.RightTo(-2.2f), S.Wait(0.5f), S.Flip(), S.Wait(1f), S.RightTo(1.5f),
            S.Flip(), S.RightTo(5.2f), S.Wait(0.5f), S.Flip(), S.Wait(1f), S.RightTo(17f),
        },

        // 3. Switch in the air: blue bar, then the red bar (switch to blue just past the join), then let go.
        [3] = new[] { S.RightTo(8.4f), S.Flip(), S.RightTo(14.2f), S.Flip(), S.Wait(0.6f, 1f), S.RightTo(20f) },

        // 4. Launch: blue sticks to the red wall magnet, switch to be shot across the pit.
        [4] = new[] { S.LeftTo(-9.8f), S.Wait(0.5f), S.Flip(), S.RightTo(17f) },

        // 5. All together: bounce up from the pad, catch the blue bar, cross the pit, drop on the far floor.
        [5] = new[]
        {
            S.RightTo(-7f), S.Wait(0.8f), S.Flip(), S.Wait(1f), S.RightTo(14.2f),
            S.Flip(), S.Wait(0.6f, 1f), S.RightTo(20f),
        },
    };

    public static IReadOnlyList<S> For(int level) => Solutions[level];

    public static int Count => Solutions.Count;
}
