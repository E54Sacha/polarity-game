using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>
/// The five levels, each adding one idea. Ground tops are at y = 0 unless noted; the ball is 1 unit wide.
/// Magnet physics to keep in mind: a magnet's force is 40 at its surface and fades to 0 at its range, and gravity
/// is about 10, so a magnet lifts the ball while the ball is closer than ~3/4 of its range.
/// Each level's solution lives in <see cref="LevelSolutions"/>; the play-mode tests replay them.
/// </summary>
public static class Levels
{
    public static readonly string[] Paths = Enumerable.Range(1, 5).Select(n => $"Assets/Scenes/Level{n}.unity").ToArray();

    /// <summary>Every scene of the game, in build order: the menu (index 0), then level n at index n.</summary>
    public static string[] AllScenes => new[] { MenuBuilder.Path }.Concat(Paths).ToArray();

    static readonly string[] Titles = { "Opposites attract", "Same colours push", "Switch in the air", "Launch", "All together" };

    public static void BuildAll()
    {
        MenuBuilder.Build(Paths.Length, Titles);
        Level1();
        Level2();
        Level3();
        Level4();
        Level5();
        EditorBuildSettings.scenes = AllScenes.Select(path => new EditorBuildSettingsScene(path, true)).ToArray();
        Debug.Log($"Magnet: built the menu and {Paths.Length} levels, and set them as the build's scenes, in order.");
    }

    /// <summary>Walls just outside the camera, so the ball can't roll out of the level.</summary>
    static void Edges(LevelBuilder level, float left, float right)
    {
        level.Wall(left - 1f, left, LevelBuilder.PitFloor - 1f, 12f);
        level.Wall(right, right + 1f, LevelBuilder.PitFloor - 1f, 12f);
    }

    // 1. Opposites attract: a blue bar lifts the red ball over a pit; switching lets go.
    static void Level1()
    {
        var level = new LevelBuilder();
        level.Camera(new Rect(-13.5f, -3.5f, 29f, 9.5f));
        Edges(level, -13f, 15.5f);
        level.Ground(-13f, 2f, 0f);
        level.Pit(2f, 7f);
        level.Ground(7f, 15.5f, 0f);
        level.Magnet(Polarity.South, 1.5f, 7.5f, 4f, 4.5f, range: 5f);
        level.Goal(13f, 0f);
        level.Player(-11.5f, 0f, Polarity.North);
        level.Save(1, Titles[0],
            "Red and blue pull together. Roll under the blue bar to be lifted, then switch colour to let go.");
    }

    // 2. Same colours push: rest on a red pad as blue, switch to red and bounce up onto the step.
    static void Level2()
    {
        var level = new LevelBuilder();
        level.Camera(new Rect(-13.5f, -3.5f, 29f, 9.5f));
        Edges(level, -13f, 15.5f);
        level.Ground(-13f, -0.6f, 0f);
        level.Magnet(Polarity.North, -3.2f, -1.2f, 0f, 0.3f, range: 2.5f);
        level.Ground(-0.6f, 7f, 1.2f);
        level.Magnet(Polarity.North, 4.2f, 6.2f, 1.2f, 1.5f, range: 2.5f);
        level.Ground(7f, 15.5f, 2.4f);
        level.Goal(13f, 2.4f);
        level.Player(-11f, 0f, Polarity.South);
        level.Save(2, Titles[1],
            "Matching colours push apart. Rest on the red pad as blue, then switch to red to bounce up.");
    }

    // 3. Switch in the air: two bars of opposite colours over one long pit.
    static void Level3()
    {
        var level = new LevelBuilder();
        level.Camera(new Rect(-13.5f, -3.5f, 36f, 9.5f));
        Edges(level, -13f, 22.5f);
        level.Ground(-13f, 2f, 0f);
        level.Pit(2f, 15f);
        level.Ground(15f, 22.5f, 0f);
        level.Magnet(Polarity.South, 1.5f, 8f, 4f, 4.5f, range: 5f);
        level.Magnet(Polarity.North, 8f, 14.5f, 4f, 4.5f, range: 5f);
        level.Goal(20f, 0f);
        level.Player(-11.5f, 0f, Polarity.North);
        level.Save(3, Titles[2],
            "Two bars, two colours. Switch while hanging to jump from one bar to the next.");
    }

    // 4. Launch: stick to a wall magnet, switch, and get shot across a pit too wide to roll over.
    static void Level4()
    {
        var level = new LevelBuilder();
        level.Camera(new Rect(-13.5f, -3.5f, 32f, 8f));
        Edges(level, -13f, 18.5f);
        level.Ground(-13f, 2f, 0f);
        level.Magnet(Polarity.North, -12.5f, -12f, 0f, 2.5f, range: 5f);
        level.Pit(2f, 7f);
        level.Ground(7f, 18.5f, -1.5f);
        level.Goal(16f, -1.5f);
        level.Player(-5f, 0f, Polarity.South);
        level.Save(4, Titles[3],
            "Too far to roll. Stick to the red wall as blue, then switch to be launched.");
    }

    // 5. Together: bounce up from a pad, catch the bar, cross the pit, let go over the far floor.
    static void Level5()
    {
        var level = new LevelBuilder();
        level.Camera(new Rect(-13.5f, -3.5f, 36f, 9.5f));
        Edges(level, -13f, 22.5f);
        level.Ground(-13f, -2f, 0f);
        level.Magnet(Polarity.North, -6.5f, -4f, 0f, 0.3f, range: 2.5f);
        level.Pit(-2f, 15f);
        level.Ground(15f, 22.5f, 0f);
        // Bottom at 4.5: from the floor (4 below) its pull, 8, can't beat gravity, so the pad's bounce is needed.
        level.Magnet(Polarity.South, -4.5f, 15f, 4.5f, 5f, range: 5f);
        level.Goal(20f, 0f);
        level.Player(-11.5f, 0f, Polarity.South);
        level.Save(5, Titles[4],
            "Bounce, hang, let go. Everything you've learned, in one go.");
    }
}
