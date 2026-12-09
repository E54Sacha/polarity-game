using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The text and buttons over a level: title and hint, restart and menu buttons, the touch buttons (on phones),
/// the keyboard help (on computers) and the end-of-level message.
/// </summary>
public class LevelUi : MonoBehaviour
{
    [SerializeField] Text title;
    [SerializeField] Text hint;
    [SerializeField] Text keyboardHelp;
    [SerializeField] Text banner;
    [SerializeField] GameObject touchButtons;

    bool touchShown;

    public void Configure(Text titleText, Text hintText, Text keyboardHelpText, Text bannerText, GameObject touchButtonsRoot)
    {
        title = titleText;
        hint = hintText;
        keyboardHelp = keyboardHelpText;
        banner = bannerText;
        touchButtons = touchButtonsRoot;
    }

    void Awake()
    {
        TouchControls.Reset();
        banner.gameObject.SetActive(false);
        // Phones get the touch buttons; computers only after a real touch (desktop browsers often claim touch).
        ShowTouch(Application.isMobilePlatform);
    }

    void Start()
    {
        LevelFlow level = LevelFlow.Current;
        title.text = $"{level.LevelNumber} · {level.Title}";
        hint.text = level.Hint;
    }

    void Update()
    {
        if (!touchShown && Input.touchCount > 0) ShowTouch(true);

        LevelFlow level = LevelFlow.Current;
        if (level != null && level.Completed && !banner.gameObject.activeSelf)
        {
            banner.text = level.IsLastLevel ? "You finished every level!" : "Level complete!";
            banner.gameObject.SetActive(true);
        }
        if (banner.gameObject.activeSelf)
        {
            // A gentle pop when it appears.
            float s = Mathf.MoveTowards(banner.transform.localScale.x, 1f, Time.deltaTime * 4f);
            banner.transform.localScale = Vector3.one * s;
        }
    }

    void ShowTouch(bool show)
    {
        touchShown = show;
        touchButtons.SetActive(show);
        keyboardHelp.gameObject.SetActive(!show);
        if (show) banner.transform.localScale = Vector3.one * 0.6f;
    }
}
