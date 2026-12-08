using UnityEngine;

/// <summary>The end of a level: the ball is drawn in and the level is complete.</summary>
[RequireComponent(typeof(Collider2D))]
public class Goal : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out PlayerController player))
        {
            player.ReachGoal(transform.position);
        }
    }
}
