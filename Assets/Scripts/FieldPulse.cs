using UnityEngine;

/// <summary>
/// Outlines that travel through a magnet's field and show what it will do to the ball right now: they move
/// in toward the magnet when it pulls the ball, and out when it pushes. Switching colour flips the direction.
/// </summary>
public class FieldPulse : MonoBehaviour
{
    [SerializeField] Magnet magnet;
    [SerializeField] SpriteRenderer[] rings;
    [SerializeField] Vector2 coreSize;
    [SerializeField] float speed = 0.5f; // ring cycles per second

    float phase;

    public void Configure(Magnet source, SpriteRenderer[] ringRenderers, Vector2 magnetSize)
    {
        magnet = source;
        rings = ringRenderers;
        coreSize = magnetSize;
    }

    void Update()
    {
        PlayerController player = LevelFlow.Current != null ? LevelFlow.Current.Player : null;
        bool pulls = player == null || magnet.Polarity.Attracts(player.Polarity);
        phase = Mathf.Repeat(phase + Time.deltaTime * speed * (pulls ? -1f : 1f), 1f);

        Color colour = magnet.Polarity.Colour();
        for (int i = 0; i < rings.Length; i++)
        {
            float t = Mathf.Repeat(phase + (float)i / rings.Length, 1f); // 0 at the magnet, 1 at the edge of its range
            rings[i].size = coreSize + Vector2.one * (2f * magnet.Range * t);
            colour.a = 0.22f * Mathf.Sin(t * Mathf.PI); // fade in and out, so rings never pop
            rings[i].color = colour;
        }
    }
}
