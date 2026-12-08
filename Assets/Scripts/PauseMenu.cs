using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    public GameObject pausedText;
    private bool isPaused = false;

    void Start()
    {
        pausedText.SetActive(false);
    }
    void OnPause()
            {
                isPaused = !isPaused;

                if (isPaused)
                {
                    pausedText.SetActive(isPaused);
                    Time.timeScale = 0f;
                }
                else
                {
                    pausedText.SetActive(isPaused);
                    Time.timeScale = 1f;
                }
            }
}
