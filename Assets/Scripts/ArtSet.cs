using UnityEngine;

/// <summary>
/// Every sprite, material, font and sound the game uses at runtime, in one asset (Assets/Art/ArtSet.asset),
/// so scripts reference one thing and the art can change without touching code.
/// </summary>
[CreateAssetMenu(menuName = "Magnet/Art Set")]
public class ArtSet : ScriptableObject
{
    [Header("Sprites")]
    public Sprite glow;
    public Sprite glowRect;
    public Sprite ring;
    public Sprite plus;
    public Sprite minus;
    public Sprite rounded;
    public Sprite outline;

    [Header("Materials")]
    [Tooltip("Additive blending for halos: light adds up, like neon.")]
    public Material glowSprite;
    [Tooltip("Additive particles with the round glow texture.")]
    public Material glowParticle;

    [Header("Fonts")]
    public Font regular;
    public Font bold;

    [Header("Sounds")]
    public AudioClip switchSound;
    public AudioClip deathSound;
    public AudioClip goalSound;
    public AudioClip winSound;
    public AudioClip clickSound;

    /// <summary>The symbol drawn on the ball and on magnets: + for red (North), − for blue (South).</summary>
    public Sprite Symbol(Polarity polarity) => polarity == Polarity.North ? plus : minus;
}
