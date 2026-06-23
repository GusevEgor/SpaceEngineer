using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public void StartGame()
    {
        SceneFlowController.StartNewGame();
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        Debug.Log("Exit requested. Application.Quit works in player builds.");
#endif
        Application.Quit();
    }
}
