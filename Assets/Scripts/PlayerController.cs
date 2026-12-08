using UnityEngine;

/// <summary>
/// The player: a magnetic ball that can roll but can't jump. Switching polarity is the only way up.
/// Keyboard: A/D or arrows to roll, Space (or click) to switch, R to restart.
/// Touch (until Day 3's buttons): hold the left or right third of the screen to roll, tap the middle to switch.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Rolling")]
    [Tooltip("Sideways push from the keys.")]
    [SerializeField] float rollForce = 25f;

    [Tooltip("The keys can't push faster than this; magnets can.")]
    [SerializeField] float maxRollSpeed = 6f;

    [Tooltip("Hard speed cap, magnets included, so the ball never tunnels through walls.")]
    [SerializeField] float maxSpeed = 18f;

    [Header("Polarity")]
    [SerializeField] Polarity polarity = Polarity.North;

    [Tooltip("Falling below this height sends the player back to the start.")]
    [SerializeField] float fallLimit = -8f;

    Rigidbody2D body;
    SpriteRenderer sprite;
    Vector2 spawnPoint;
    float rollInput;

    public Polarity Polarity => polarity;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        spawnPoint = body.position;
        // On a phone, a tap would also count as a mouse click and switch twice.
        Input.simulateMouseWithTouches = false;
        ShowPolarity();
    }

    // Input is read every frame; physics runs in FixedUpdate at a steady 50 times a second.
    void Update()
    {
        rollInput = Input.GetAxisRaw("Horizontal");
        bool switchPressed = Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0);

        foreach (Touch touch in Input.touches)
        {
            float x = touch.position.x / Screen.width;
            if (x < 1f / 3f) rollInput = -1f;
            else if (x > 2f / 3f) rollInput = 1f;
            else if (touch.phase == TouchPhase.Began) switchPressed = true;
        }

        if (switchPressed)
        {
            polarity = polarity.Flipped();
            ShowPolarity();
        }

        if (Input.GetKeyDown(KeyCode.R) || body.position.y < fallLimit)
        {
            Respawn();
        }
    }

    void FixedUpdate()
    {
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

    public void Respawn()
    {
        body.position = spawnPoint;
        body.linearVelocity = Vector2.zero;
        body.angularVelocity = 0f;
    }

    void ShowPolarity()
    {
        if (sprite != null)
        {
            sprite.color = polarity.Colour();
        }
    }
}
