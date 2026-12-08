using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A fixed magnet. It pulls or pushes the player while the player is within <see cref="range"/> of its surface.
/// The force is strongest at the surface and fades to zero at the edge of the range.
/// </summary>
public class Magnet : MonoBehaviour
{
    /// <summary>Every active magnet, so the player can add up their forces without searching the scene.</summary>
    public static readonly List<Magnet> All = new();

    [SerializeField] Polarity polarity = Polarity.South;

    [Tooltip("Force at the magnet's surface (gravity on the player is about 10).")]
    [SerializeField] float strength = 40f;

    [Tooltip("How far from the surface the magnet reaches, in world units.")]
    [SerializeField] float range = 5f;

    Collider2D shape;

    public Polarity Polarity => polarity;
    public float Range => range;

    void Awake() => shape = GetComponent<Collider2D>();
    void OnEnable() => All.Add(this);
    void OnDisable() => All.Remove(this);

    /// <summary>The force this magnet puts on a body at <paramref name="point"/> with the pole <paramref name="other"/>.</summary>
    public Vector2 ForceOn(Vector2 point, Polarity other)
    {
        // Measure from the nearest point of the magnet's shape, so a long bar pulls along its whole length.
        Vector2 nearest = shape != null ? shape.ClosestPoint(point) : (Vector2)transform.position;
        Vector2 toMagnet = nearest - point;
        float distance = toMagnet.magnitude;
        if (distance > range)
        {
            return Vector2.zero;
        }

        // ClosestPoint gives the point itself when it's inside the shape: fall back to the centre.
        Vector2 direction = distance > 0.001f ? toMagnet / distance : ((Vector2)transform.position - point).normalized;
        float size = strength * (1f - distance / range);
        return polarity.Attracts(other) ? direction * size : -direction * size;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = polarity.Colour();
        Gizmos.DrawWireSphere(transform.position, range);
    }
}
