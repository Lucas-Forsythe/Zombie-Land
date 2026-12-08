using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelTimer : MonoBehaviour
{
    [Header("Timer")]
    [SerializeField] private float timeLimit = 90f;
    [SerializeField] private bool startOnAwake = true;

    [Header("UI")]
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color warningColor = Color.red;
    [SerializeField] private float warningThreshold = 10f;

    [Header("Next Level")]
    [Tooltip("Leave empty to load the next scene in the Build Profile (current index + 1).")]
    [SerializeField] private string overrideSceneName = "";
    [Tooltip("If there is no next scene, go back to this build index (0 = first scene, e.g. main menu).")]
    [SerializeField] private int fallbackBuildIndex = 0;

    private float timeRemaining;
    private bool running;
    private bool finished;

    void Start()
    {
        timeRemaining = timeLimit;
        running = startOnAwake;
        UpdateDisplay();
    }

    void Update()
    {
        if (!running || finished) return;

        // Time.deltaTime is scaled, so the timer freezes automatically
        // when the pause menu sets Time.timeScale to 0.
        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            UpdateDisplay();
            Finish();
            return;
        }

        UpdateDisplay();
    }

    void UpdateDisplay()
    {
        if (timerText == null) return;

        // Round up so it shows 0:01 until the very end
        int totalSeconds = Mathf.CeilToInt(timeRemaining);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        timerText.text = $"{minutes}:{seconds:00}";
        timerText.color = timeRemaining <= warningThreshold ? warningColor : normalColor;
    }

    void Finish()
    {
        finished = true;
        running = false;

        // Make sure we never carry a paused state into the next scene
        Time.timeScale = 1f;

        if (!string.IsNullOrEmpty(overrideSceneName))
        {
            SceneManager.LoadScene(overrideSceneName);
            return;
        }

        int next = SceneManager.GetActiveScene().buildIndex + 1;

        if (next >= SceneManager.sceneCountInBuildSettings)
            next = fallbackBuildIndex;

        SceneManager.LoadScene(next);
    }

    // Optional hooks for other scripts or UI events
    public void StartTimer() { running = true; }
    public void StopTimer() { running = false; }
    public void AddTime(float seconds) { timeRemaining += seconds; UpdateDisplay(); }
    public float TimeRemaining => timeRemaining;
}