using System;
using UnityEngine;

/// <summary>What the player is doing. Each state decides what input and physics do.</summary>
public enum PlayerState
{
    Playing,  // input and magnets move the ball
    Dying,    // the ball shrinks away, then respawns at the start
    Complete, // the ball is drawn into the goal; the level is over
}

/// <summary>
/// The player: a magnetic ball that can roll but can't jump. Switching polarity is the only way up.
/// Commands come from <see cref="InputSource"/>: the keyboard and touch screen, or a replay in tests.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Rolling")]
    [Tooltip("Sideways push from the keys, on the ground and in the air.")]
    [SerializeField] float rollForce = 25f;

    [Tooltip("The keys can't push faster than this; magnets can.")]
    [SerializeField] float maxRollSpeed = 6f;

    [Tooltip("Hard speed cap, magnets included, so the ball never tunnels through walls.")]
    [SerializeField] float maxSpeed = 18f;

    [Header("Polarity")]
    [Tooltip("The colour the ball starts each attempt with.")]
    [SerializeField] Polarity startPolarity = Polarity.North;

    [Header("States")]
    [Tooltip("Falling below this height counts as a death.")]
    [SerializeField] float fallLimit = -10f;

    [SerializeField] float dyingSeconds = 0.35f;
    [SerializeField] float completeSeconds = 0.45f;

    Rigidbody2D body;
    SpriteRenderer sprite;
    Vector2 spawnPoint;
    Vector3 baseScale;
    Polarity polarity;
    float rollInput;
    float stateTime;
    Vector2 goalCentre;

    public IPlayerInput InputSource { get; set; } = new DeviceInput();
    public PlayerState State { get; private set; } = PlayerState.Playing;
    public Polarity Polarity => polarity;
    public Polarity StartPolarity => startPolarity;
    public Vector2 SpawnPoint => spawnPoint;

    /// <summary>Raised when the ball touches a hazard or falls out of the level, with where it happened.</summary>
    public event Action<Vector2, string> Died;
    public event Action Restarted;
    public event Action ReachedGoal;

    /// <summary>The ball's colour changed; <c>byPlayer</c> is false when a respawn reset it.</summary>
    public event Action<Polarity, bool> PolarityChanged;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        spawnPoint = body.position;
        baseScale = transform.localScale;
        // On a phone, a tap would also count as a mouse click and switch twice.
        Input.simulateMouseWithTouches = false;
        SetPolarity(startPolarity);
    }

    // Input is read every frame; physics runs in FixedUpdate at a steady 50 times a second.
    void Update()
    {
        stateTime += Time.deltaTime;
        switch (State)
        {
            case PlayerState.Playing:
                InputSource.Read(this, out rollInput, out bool switchPressed, out bool restartPressed);
                if (switchPressed) SetPolarity(polarity.Flipped(), byPlayer: true);
                if (restartPressed)
                {
                    Respawn();
                    Restarted?.Invoke();
                }
                else if (body.position.y < fallLimit)
                {
                    Die("fell");
                }
                break;

            case PlayerState.Dying:
                transform.localScale = baseScale * Mathf.Max(0f, 1f - stateTime / dyingSeconds);
                if (stateTime >= dyingSeconds) Respawn();
                break;

            case PlayerState.Complete:
                float t = Mathf.Clamp01(stateTime / completeSeconds);
                transform.position = Vector2.Lerp(transform.position, goalCentre, t);
                transform.localScale = baseScale * (1f - 0.7f * t);
                break;
        }
    }

    void FixedUpdate()
    {
        if (State != PlayerState.Playing) return;

        // Roll, unless already rolling that way at full speed (pushing the other way always works).
        float vx = body.linearVelocity.x;
        bool belowRollSpeed = Mathf.Abs(vx) < maxRollSpeed || Mathf.Sign(rollInput) != Mathf.Sign(vx);
        if (rollInput != 0f && belowRollSpeed)
        {
            body.AddForce(Vector2.right * (rollInput * rollForce));
        }

        // Add up every magnet's pull or push.
        foreach (Magnet magnet in Magnet.All)
        {
            body.AddForce(magnet.ForceOn(body.position, polarity));
        }

        if (body.linearVelocity.sqrMagnitude > maxSpeed * maxSpeed)
        {
            body.linearVelocity = body.linearVelocity.normalized * maxSpeed;
        }
    }

    /// <summary>Hazards call this. <paramref name="cause"/> names what killed the ball, for the playtest log.</summary>
    public void Die(string cause)
    {
        if (State != PlayerState.Playing) return;
        Vector2 where = body.position;
        EnterState(PlayerState.Dying);
        Died?.Invoke(where, cause);
    }

    /// <summary>The goal calls this: the ball is drawn into it and stops.</summary>
    public void ReachGoal(Vector2 centre)
    {
        if (State != PlayerState.Playing) return;
        goalCentre = centre;
        EnterState(PlayerState.Complete);
        ReachedGoal?.Invoke();
    }

    /// <summary>Back to the start, with the start colour, ready to play.</summary>
    public void Respawn()
    {
        transform.localScale = baseScale;
        transform.position = spawnPoint;
        body.position = spawnPoint;
        body.linearVelocity = Vector2.zero;
        body.angularVelocity = 0f;
        SetPolarity(startPolarity);
        EnterState(PlayerState.Playing);
    }

    void EnterState(PlayerState next)
    {
        State = next;
        stateTime = 0f;
        rollInput = 0f;
        // Outside Playing, physics and magnets leave the ball alone.
        body.simulated = next == PlayerState.Playing;
    }

    void SetPolarity(Polarity next, bool byPlayer = false)
    {
        polarity = next;
        if (sprite != null) sprite.color = polarity.Colour();
        PolarityChanged?.Invoke(polarity, byPlayer);
    }
}
