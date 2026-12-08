using UnityEngine;

/// <summary>The two magnetic poles. Opposite poles attract, the same poles repel.</summary>
public enum Polarity
{
    North,
    South,
}

public static class PolarityExtensions
{
    public static Polarity Flipped(this Polarity polarity) =>
        polarity == Polarity.North ? Polarity.South : Polarity.North;

    /// <summary>True when the two poles pull together (they're different).</summary>
    public static bool Attracts(this Polarity a, Polarity b) => a != b;

    public static Color Colour(this Polarity polarity) =>
        polarity == Polarity.North ? Palette.North : Palette.South;
}
