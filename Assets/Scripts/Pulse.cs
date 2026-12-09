using UnityEngine;

/// <summary>Makes a glow breathe: its transparency rises and falls slowly.</summary>
[RequireComponent(typeof(SpriteRenderer))]
public class Pulse : MonoBehaviour
{
    [SerializeField] float minAlpha = 0.35f;
    [SerializeField] float maxAlpha = 0.7f;
    [SerializeField] float speed = 1.5f;

    SpriteRenderer glow;
    float offset;

    public void Configure(float min, float max, float pulseSpeed)
    {
        minAlpha = min;
        maxAlpha = max;
        speed = pulseSpeed;
    }

    void Awake()
    {
        glow = GetComponent<SpriteRenderer>();
        offset = transform.position.x * 0.7f; // neighbouring glows don't breathe in step
    }

    void Update()
    {
        Color c = glow.color;
        c.a = Mathf.Lerp(minAlpha, maxAlpha, 0.5f + 0.5f * Mathf.Sin(Time.time * speed + offset));
        glow.color = c;
    }
}
