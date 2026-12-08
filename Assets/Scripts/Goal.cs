using UnityEngine;

/// <summary>The end of a level. For now it counts the run as finished and sends the player back to the start.</summary>
[RequireComponent(typeof(Collider2D))]
public class Goal : MonoBehaviour
{
    public static int Reached { get; private set; }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out PlayerController player))
        {
            Reached++;
            Debug.Log($"Goal reached ({Reached})");
            player.Respawn();
        }
    }
}
