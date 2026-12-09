using UnityEngine;

/// <summary>The ball's neon look: a halo in its colour and its + or − symbol, updated when the colour changes.</summary>
[RequireComponent(typeof(PlayerController))]
public class PlayerLook : MonoBehaviour
{
    [SerializeField] ArtSet art;
    [SerializeField] SpriteRenderer halo;
    [SerializeField] SpriteRenderer symbol;

    PlayerController player;
    float flash; // 1 right after a switch, fading to 0: the halo flares

    public void Configure(ArtSet artSet, SpriteRenderer haloRenderer, SpriteRenderer symbolRenderer)
    {
        art = artSet;
        halo = haloRenderer;
        symbol = symbolRenderer;
    }

    void Awake() => player = GetComponent<PlayerController>();
    void OnEnable() => player.PolarityChanged += OnPolarityChanged;
    void OnDisable() => player.PolarityChanged -= OnPolarityChanged;
    void Start() => Show(player.Polarity);

    void OnPolarityChanged(Polarity polarity, bool byPlayer)
    {
        Show(polarity);
        if (byPlayer) flash = 1f;
    }

    void Show(Polarity polarity)
    {
        symbol.sprite = art.Symbol(polarity);
        Color c = polarity.Colour();
        c.a = 0.85f;
        halo.color = c;
    }

    void Update()
    {
        // The halo breathes slowly, and flares for a moment after a switch.
        flash = Mathf.MoveTowards(flash, 0f, Time.deltaTime * 3f);
        float size = 2.4f + 0.12f * Mathf.Sin(Time.time * 3f) + 1.2f * flash;
        halo.transform.localScale = Vector3.one * size;
        // The halo stays upright and round while the ball rolls.
        halo.transform.rotation = Quaternion.identity;
    }
}
