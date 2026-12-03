using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndManager : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private string scoreFormat = "Score: {0}";

    [Tooltip("Build index of the first level. Play Again loads this.")]
    [SerializeField] private int firstLevelBuildIndex = 1;

    private void Start()
    {
        Time.timeScale = 1f;

        // The game scene may have locked the cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // ScoreManager.Score is static, so it survives the scene change
        // even though there is no ScoreManager object in this scene.
        if (scoreText != null)
            scoreText.text = string.Format(scoreFormat, ScoreManager.Score);
    }

    public void PlayAgain()
    {
        ScoreManager.ClearScore();
        Time.timeScale = 1f;
        SceneManager.LoadScene(firstLevelBuildIndex);
    }

    public void QuitGame()
    {
        Debug.Log("Game Quit");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}