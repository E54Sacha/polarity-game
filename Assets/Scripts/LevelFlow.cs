using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// One per level scene: its number, title and hint, the run's numbers (time, deaths, restarts), saving progress,
/// sending the run to the portfolio API, and moving on once the goal is reached.
/// Scenes in Build Settings: the menu first (index 0), then level n at index n.
/// </summary>
public class LevelFlow : MonoBehaviour
{
    /// <summary>Tests turn this off so the level stays loaded after it's completed.</summary>
    public static bool AutoAdvance = true;

    public static LevelFlow Current { get; private set; }

    public const int MenuScene = 0;
    public static int LevelCount => SceneManager.sceneCountInBuildSettings - 1;
    public static void LoadLevel(int level) => SceneManager.LoadScene(level);
    public static void LoadMenu() => SceneManager.LoadScene(MenuScene);

    const int MaxDeathsReported = 500; // the API's limit
    const float PendingEvery = 2f;     // seconds between updates of the run kept for "page closed"

    [SerializeField] int levelNumber = 1;
    [SerializeField] string title = "";
    [SerializeField, TextArea] string hint = "";
    [SerializeField] PlayerController player;

    RunReport run;
    float sinceSpawn;   // time since the last (re)start: what counts as the level's time
    float nextPending;
    bool leaving;

    public int LevelNumber => levelNumber;
    public string Title => title;
    public string Hint => hint;
    public PlayerController Player => player;
    public bool IsLastLevel => levelNumber >= LevelCount;

    public float Elapsed { get; private set; } // total time on this level, restarts included
    public int Deaths { get; private set; }
    public int Restarts { get; private set; }
    public bool Completed { get; private set; }

    /// <summary>Set by the level builder in the editor.</summary>
    public void Configure(int number, string levelTitle, string levelHint, PlayerController levelPlayer)
    {
        levelNumber = number;
        title = levelTitle;
        hint = levelHint;
        player = levelPlayer;
    }

    void Awake()
    {
        Current = this;
        run = new RunReport { player = Progress.PlayerId, build = Application.version, level = levelNumber };
    }

    void OnEnable()
    {
        player.Died += OnDied;
        player.Restarted += OnRestarted;
        player.ReachedGoal += OnReachedGoal;
    }

    void OnDisable()
    {
        player.Died -= OnDied;
        player.Restarted -= OnRestarted;
        player.ReachedGoal -= OnReachedGoal;
    }

    void Update()
    {
        if (Completed || leaving) return;
        Elapsed += Time.deltaTime;
        sinceSpawn += Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            GoToMenu();
            return;
        }
        if (Time.unscaledTime >= nextPending)
        {
            nextPending = Time.unscaledTime + PendingEvery;
            Telemetry.SetPending(Report("left"));
        }
    }

    /// <summary>Leave for the menu (Esc or the Menu button). An unfinished run is sent as "menu".</summary>
    public void GoToMenu()
    {
        if (leaving) return;
        leaving = true;
        if (!Completed) SendRun("menu");
        LoadMenu();
    }

    void OnDied(Vector2 where, string cause)
    {
        Deaths++;
        if (run.deaths.Count < MaxDeathsReported)
        {
            run.deaths.Add(new DeathReport { x = Round(where.x), y = Round(where.y), t = Round(Elapsed), cause = cause });
        }
        sinceSpawn = 0f;
        Telemetry.SetPending(Report("left"));
        Debug.Log($"Level {levelNumber}: died ({cause}) at ({where.x:F1}, {where.y:F1})");
    }

    void OnRestarted()
    {
        Restarts++;
        sinceSpawn = 0f;
    }

    void OnReachedGoal()
    {
        Completed = true;
        Progress.RecordCompletion(levelNumber, sinceSpawn);
        SendRun("complete");
        Debug.Log($"Level {levelNumber}: complete in {sinceSpawn:F1} s ({Elapsed:F1} s in all), {Deaths} deaths, {Restarts} restarts");
        if (AutoAdvance) StartCoroutine(LoadNext());
    }

    void SendRun(string outcome)
    {
        Telemetry.SetPending(null);
        Telemetry.Send(Report(outcome));
    }

    RunReport Report(string outcome)
    {
        run.outcome = outcome;
        run.seconds = Round(Elapsed);
        run.restarts = Restarts;
        return run;
    }

    static float Round(float value) => Mathf.Round(value * 100f) / 100f;

    IEnumerator LoadNext()
    {
        yield return new WaitForSeconds(IsLastLevel ? 3.5f : 1.5f);
        if (IsLastLevel) LoadMenu();
        else LoadLevel(levelNumber + 1);
    }
}
