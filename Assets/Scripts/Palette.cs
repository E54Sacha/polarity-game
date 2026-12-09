using UnityEngine;

/// <summary>Every colour in the game, in one place, so polarity always reads the same way.</summary>
public static class Palette
{
    public static readonly Color North = Hex("#FF5A5F");      // warm coral
    public static readonly Color South = Hex("#2EC4F1");      // cool cyan
    public static readonly Color Background = Hex("#1B1F3B"); // deep navy
    public static readonly Color Ground = Hex("#E9E4D9");     // off-white: outlines of solid blocks, text
    public static readonly Color Panel = Hex("#2B3163");      // inside of solid blocks and buttons
    public static readonly Color Goal = Hex("#7BE495");       // mint
    public static readonly Color Hazard = Hex("#FFB627");     // amber: not a polarity colour, so it never reads as a magnet

    /// <summary>A magnet's field: its colour, almost transparent.</summary>
    public static Color Field(Polarity polarity)
    {
        Color c = polarity.Colour();
        c.a = 0.08f;
        return c;
    }

    static Color Hex(string hex) => ColorUtility.TryParseHtmlString(hex, out Color c) ? c : Color.magenta;
}
