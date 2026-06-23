using UnityEngine;

public class LevelInputController : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;

    private bool paused;

    private void Awake()
    {
        SceneFlowController.ResetGlobalState();

        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
            SceneFlowController.RestartCurrentLevel();

        if (Input.GetKeyDown(KeyCode.Escape))
            SetPaused(!paused);
    }

    public void Resume()
    {
        SetPaused(false);
    }

    public void RestartLevel()
    {
        SceneFlowController.RestartCurrentLevel();
    }

    public void LoadMainMenu()
    {
        SceneFlowController.LoadMainMenu();
    }

    private void SetPaused(bool value)
    {
        paused = value;
        Time.timeScale = paused ? 0f : 1f;

        if (pausePanel != null)
            pausePanel.SetActive(paused);
    }
}
