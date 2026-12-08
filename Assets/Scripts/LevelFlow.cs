using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// One per level scene: its number, title and hint, the run's numbers (time, deaths, restarts), and moving on to
/// the next level once the goal is reached. Levels are the scenes in Build Settings, in order (level 1 = index 0).
/// </summary>
public class LevelFlow : MonoBehaviour
{
    /// <summary>Tests turn this off so the level stays loaded after it's completed.</summary>
    public static bool AutoAdvance = true;

    public static LevelFlow Current { get; private set; }

    [SerializeField] int levelNumber = 1;
    [SerializeField] string title = "";
    [SerializeField, TextArea] string hint = "";
    [SerializeField] PlayerController player;

    public int LevelNumber => levelNumber;
    public string Title => title;
    public string Hint => hint;
    public PlayerController Player => player;
    public static int LevelCount => SceneManager.sceneCountInBuildSettings;
    public bool IsLastLevel => levelNumber >= LevelCount;

    public float Elapsed { get; private set; }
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

    void Awake() => Current = this;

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
        if (!Completed) Elapsed += Time.deltaTime;
    }

    void OnDied(Vector2 where, string cause)
    {
        Deaths++;
        Debug.Log($"Level {levelNumber}: died ({cause}) at ({where.x:F1}, {where.y:F1})");
    }

    void OnRestarted() => Restarts++;

    void OnReachedGoal()
    {
        Completed = true;
        Debug.Log($"Level {levelNumber}: complete in {Elapsed:F1} s, {Deaths} deaths, {Restarts} restarts");
        if (AutoAdvance) StartCoroutine(LoadNext());
    }

    IEnumerator LoadNext()
    {
        yield return new WaitForSeconds(IsLastLevel ? 3f : 1.2f);
        // Build index = level number - 1, so the next level's index is this level's number.
        SceneManager.LoadScene(IsLastLevel ? 0 : levelNumber);
    }
}
