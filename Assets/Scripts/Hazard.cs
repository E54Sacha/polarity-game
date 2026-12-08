using UnityEngine;

/// <summary>Spikes: touching them sends the ball back to the start of the level.</summary>
[RequireComponent(typeof(Collider2D))]
public class Hazard : MonoBehaviour
{
    [Tooltip("Recorded in the playtest log, e.g. \"spikes\".")]
    [SerializeField] string cause = "spikes";

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out PlayerController player))
        {
            player.Die(cause);
        }
    }
}
