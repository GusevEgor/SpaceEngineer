using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class LevelCompleteUI : MonoBehaviour
{
    [SerializeField] private string nextSceneName = "MainMenu";
    [SerializeField] private TMP_Text completeText;

    private void Awake()
    {
        Time.timeScale = 1f;
        ConfigureCompleteText();
        BindButtons();
    }

    public void SetCompleteMessage(string message)
    {
        EnsureCompleteText();

        if (completeText != null)
            completeText.text = message;

        ConfigureCompleteText();
    }

    public void SetNextSceneName(string sceneName)
    {
        nextSceneName = sceneName;
    }

    public void LoadNextLevel()
    {
        string currentSceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        string targetSceneName = string.IsNullOrWhiteSpace(nextSceneName)
            ? SceneFlowController.GetNextSceneName(currentSceneName)
            : nextSceneName;

        if (currentSceneName == SceneFlowController.Level1Scene && targetSceneName == SceneFlowController.MainMenuScene)
            targetSceneName = SceneFlowController.Level2Scene;

        Debug.Log("Loading next scene from " + currentSceneName + " to " + targetSceneName);

        if (!string.IsNullOrWhiteSpace(targetSceneName))
        {
            SceneFlowController.LoadScene(targetSceneName);
            return;
        }

        SceneFlowController.LoadNextLevel(currentSceneName);
    }

    public void RestartLevel()
    {
        SceneFlowController.RestartCurrentLevel();
    }

    public void LoadMainMenu()
    {
        SceneFlowController.LoadMainMenu();
    }

    private void ConfigureCompleteText()
    {
        EnsureCompleteText();

        if (completeText == null)
            return;

        completeText.color = Color.white;
        completeText.alignment = TextAlignmentOptions.Center;
        completeText.fontStyle = FontStyles.Bold;
        completeText.enableAutoSizing = true;
        completeText.fontSizeMin = 28f;
        completeText.fontSizeMax = 48f;
        completeText.outlineColor = new Color32(0, 0, 0, 255);
        completeText.outlineWidth = 0.35f;

        RectTransform rectTransform = completeText.rectTransform;
        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.anchoredPosition = new Vector2(0f, 95f);
        rectTransform.sizeDelta = new Vector2(560f, 95f);

        Image panelImage = GetComponent<Image>();

        if (panelImage != null)
            panelImage.color = new Color(0.02f, 0.04f, 0.08f, 0.88f);

        ConfigureButtons();
    }

    private void EnsureCompleteText()
    {
        if (completeText != null)
            return;

        TMP_Text[] texts = GetComponentsInChildren<TMP_Text>(true);

        foreach (TMP_Text text in texts)
        {
            if (text.gameObject.name == "LevelCompleteText")
            {
                completeText = text;
                return;
            }
        }

        if (texts.Length > 0)
            completeText = texts[0];
    }

    private void ConfigureButtons()
    {
        Button[] buttons = GetComponentsInChildren<Button>(true);

        foreach (Button button in buttons)
        {
            bool isPrimaryButton = button.gameObject.name == "NextLevelButton" || button.gameObject.name == "ContinueButton";
            Image image = button.GetComponent<Image>();

            if (image != null)
                image.color = isPrimaryButton ? Color.white : new Color(0.05f, 0.12f, 0.22f, 0.98f);

            TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);

            if (label == null)
                continue;

            label.color = isPrimaryButton ? Color.black : Color.white;
            label.fontStyle = FontStyles.Bold;
            label.enableAutoSizing = true;
            label.fontSizeMin = 18f;
            label.fontSizeMax = 28f;
            label.outlineColor = new Color32(0, 0, 0, 255);
            label.outlineWidth = isPrimaryButton ? 0f : 0.18f;
        }
    }

    private void BindButtons()
    {
        Button[] buttons = GetComponentsInChildren<Button>(true);

        foreach (Button button in buttons)
            BindButtonByName(button);

        Button[] sceneButtons = FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (Button button in sceneButtons)
            BindButtonByName(button);
    }

    private void BindButtonByName(Button button)
    {
        string buttonName = button.gameObject.name;
        TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
        string labelText = label != null ? label.text.Trim().ToLowerInvariant() : string.Empty;

        if (buttonName == "NextLevelButton" || buttonName == "ContinueButton" || labelText == "next level" || labelText == "continue")
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(LoadNextLevel);
        }
        else if (buttonName == "RestartButton" || labelText == "restart")
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(RestartLevel);
        }
        else if (buttonName == "MainMenuButton" || labelText == "main menu")
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(LoadMainMenu);
        }
    }
}
