using UnityEngine;

public class FinalMenuController : MonoBehaviour
{
    private void Awake()
    {
        SceneFlowController.ResetGlobalState();
    }

    public void PlayAgain()
    {
        SceneFlowController.StartNewGame();
    }

    public void LoadMainMenu()
    {
        SceneFlowController.LoadMainMenu();
    }
}
