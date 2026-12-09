using UnityEngine;
using UnityEngine.UI;

/// <summary>The title screen: pick an unlocked level, see best times, and turn play data on or off.</summary>
public class MenuScreen : MonoBehaviour
{
    [SerializeField] ArtSet art;
    [SerializeField] Button[] levelButtons;
    [SerializeField] Text[] levelDetails; // under each number: "Best 12.3 s", "New" or "Locked"
    [SerializeField] Button dataButton;
    [SerializeField] Text dataLabel;

    AudioSource audioSource;

    public void Configure(ArtSet artSet, Button[] buttons, Text[] details, Button dataToggle, Text dataToggleLabel)
    {
        art = artSet;
        levelButtons = buttons;
        levelDetails = details;
        dataButton = dataToggle;
        dataLabel = dataToggleLabel;
    }

    void Awake()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    void Start()
    {
        Telemetry.WakeServer();
        for (int i = 0; i < levelButtons.Length; i++)
        {
            int level = i + 1;
            bool open = Progress.IsUnlocked(level);
            levelButtons[i].interactable = open;
            // Locked cards fade back as a whole (outline and text too, not just the fill).
            var fade = levelButtons[i].gameObject.AddComponent<CanvasGroup>();
            fade.alpha = open ? 1f : 0.4f;
            float best = Progress.BestTime(level);
            // Invariant culture: "12.3", not "12,3" on a French computer (the game's text is English).
            string bestText = best.ToString("F1", System.Globalization.CultureInfo.InvariantCulture);
            levelDetails[i].text = !open ? "Locked" : best >= 0f ? $"Best {bestText} s" : "New";
            levelButtons[i].onClick.AddListener(() => Play(level));
        }
        dataButton.onClick.AddListener(ToggleData);
        ShowDataLabel();
    }

    void Update()
    {
        // Keyboard: Enter or Space plays the newest unlocked level.
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
        {
            Play(Mathf.Min(Progress.HighestUnlocked, levelButtons.Length));
        }
    }

    void Play(int level)
    {
        Click();
        LevelFlow.LoadLevel(level);
    }

    void ToggleData()
    {
        Click();
        Progress.TelemetryOn = !Progress.TelemetryOn;
        ShowDataLabel();
    }

    void ShowDataLabel() => dataLabel.text = Progress.TelemetryOn ? "Play data: ON" : "Play data: OFF";

    void Click()
    {
        if (art.clickSound != null) audioSource.PlayOneShot(art.clickSound, 0.6f);
    }
}
