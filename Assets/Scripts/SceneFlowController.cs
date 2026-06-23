using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

public static class SceneFlowController
{
    public const string MainMenuScene = "MainMenu";
    public const string Level1Scene = "Level1";
    public const string Level2Scene = "Level2";
    public const string Level3Scene = "Level3";
    public const string FinalScene = "Final";

    public static void StartNewGame()
    {
        LoadScene(Level1Scene);
    }

    public static void LoadNextLevel(string currentSceneName)
    {
        string nextSceneName = GetNextSceneName(currentSceneName);

        if (!string.IsNullOrWhiteSpace(nextSceneName))
            LoadScene(nextSceneName);
        else
            LoadScene(MainMenuScene);
    }

    public static string GetNextSceneName(string currentSceneName)
    {
        switch (currentSceneName)
        {
            case MainMenuScene:
                return Level1Scene;
            case Level1Scene:
                return Level2Scene;
            case Level2Scene:
                return Level3Scene;
            case Level3Scene:
                return FinalScene;
            default:
                return MainMenuScene;
        }
    }

    public static void RestartCurrentLevel()
    {
        LoadScene(SceneManager.GetActiveScene().name);
    }

    public static void LoadMainMenu()
    {
        LoadScene(MainMenuScene);
    }

    public static void LoadScene(string sceneName)
    {
        ResetGlobalState();

#if UNITY_EDITOR
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            string scenePath = "Assets/" + sceneName + ".unity";

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) != null)
            {
                Debug.Log("Loading editor scene by path: " + scenePath);
                EditorSceneManager.LoadSceneInPlayMode(scenePath, new LoadSceneParameters(LoadSceneMode.Single));
                return;
            }
        }
#endif

        SceneManager.LoadScene(sceneName);
    }

    public static void ResetGlobalState()
    {
        Time.timeScale = 1f;
        Physics2D.gravity = Vector2.down * 9.81f;

        if (WorldTimeController.Instance != null)
            WorldTimeController.Instance.ResetController();
    }
}
