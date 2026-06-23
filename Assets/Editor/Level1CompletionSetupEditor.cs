using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class Level1CompletionSetupEditor
{
    private const string Level1Path = "Assets/Level1.unity";

    [MenuItem("Space Engineer/Setup Level1 Completion UI")]
    public static void SetupLevel1CompletionUI()
    {
        Scene scene = EditorSceneManager.OpenScene(Level1Path, OpenSceneMode.Single);

        GameObject winPanel = GameObject.Find("WinPanel");
        GameObject nextButtonObject = GameObject.Find("NextLevelButton");
        TMP_Text partsText = FindTmpText("PartsText");
        TMP_Text completeText = FindTmpText("LevelCompleteText");

        if (winPanel == null)
            throw new System.InvalidOperationException("WinPanel was not found in Level1.");

        ConfigurePanel(winPanel);

        LevelCompleteUI levelCompleteUI = winPanel.GetComponent<LevelCompleteUI>();

        if (levelCompleteUI == null)
            levelCompleteUI = winPanel.AddComponent<LevelCompleteUI>();

        SerializedObject serializedUI = new SerializedObject(levelCompleteUI);
        serializedUI.FindProperty("nextSceneName").stringValue = SceneFlowController.Level2Scene;
        serializedUI.FindProperty("completeText").objectReferenceValue = completeText;
        serializedUI.ApplyModifiedPropertiesWithoutUndo();

        if (completeText != null)
            ConfigureCompleteText(completeText);

        ConfigureObjectiveText(partsText);

        Button continueButton = EnsureButton(winPanel.transform, nextButtonObject, "ContinueButton", "Continue", new Vector2(0f, -60f), true);
        Button restartButton = EnsureButton(winPanel.transform, GameObject.Find("RestartButton"), "RestartButton", "Restart", new Vector2(0f, -125f), false);
        Button mainMenuButton = EnsureButton(winPanel.transform, GameObject.Find("MainMenuButton"), "MainMenuButton", "Main menu", new Vector2(0f, -190f), false);

        SetButtonAction(continueButton, levelCompleteUI, nameof(LevelCompleteUI.LoadNextLevel));
        SetButtonAction(restartButton, levelCompleteUI, nameof(LevelCompleteUI.RestartLevel));
        SetButtonAction(mainMenuButton, levelCompleteUI, nameof(LevelCompleteUI.LoadMainMenu));

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        Debug.Log("Level1 completion UI setup completed.");
    }

    private static TMP_Text FindTmpText(string objectName)
    {
        GameObject obj = GameObject.Find(objectName);
        return obj != null ? obj.GetComponent<TMP_Text>() : null;
    }

    private static void ConfigureObjectiveText(TMP_Text text)
    {
        if (text == null)
            return;

        RectTransform rectTransform = text.rectTransform;
        rectTransform.anchorMin = new Vector2(0f, 1f);
        rectTransform.anchorMax = new Vector2(0f, 1f);
        rectTransform.pivot = new Vector2(0f, 1f);
        rectTransform.anchoredPosition = new Vector2(24f, -24f);
        rectTransform.sizeDelta = new Vector2(560f, 64f);

        text.alignment = TextAlignmentOptions.TopLeft;
        text.enableWordWrapping = false;
        text.enableAutoSizing = true;
        text.fontSizeMin = 18f;
        text.fontSizeMax = 32f;

        EditorUtility.SetDirty(text);
    }

    private static void ConfigureCompleteText(TMP_Text text)
    {
        text.text = "Engine repaired";
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.white;
        text.fontSize = 44f;
        text.enableAutoSizing = true;
        text.fontSizeMin = 28f;
        text.fontSizeMax = 48f;

        RectTransform rectTransform = text.rectTransform;
        rectTransform.sizeDelta = new Vector2(520f, 90f);

        text.enableVertexGradient = false;
        text.outlineColor = new Color32(0, 0, 0, 255);
        text.outlineWidth = 0.28f;
        text.fontStyle = FontStyles.Bold;

        EditorUtility.SetDirty(text);
    }

    private static Button EnsureButton(Transform parent, GameObject existingObject, string objectName, string label, Vector2 anchoredPosition, bool isPrimary)
    {
        GameObject buttonObject = existingObject != null ? existingObject : new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonObject.name = objectName;
        buttonObject.layer = LayerMask.NameToLayer("UI");
        buttonObject.transform.SetParent(parent, false);

        RectTransform rectTransform = buttonObject.GetComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.anchoredPosition = anchoredPosition;
        rectTransform.sizeDelta = new Vector2(220f, 50f);

        Image image = buttonObject.GetComponent<Image>();

        if (image != null)
            image.color = isPrimary ? Color.white : new Color(0.05f, 0.12f, 0.22f, 0.98f);

        Button button = buttonObject.GetComponent<Button>();

        if (button == null)
            button = buttonObject.AddComponent<Button>();

        TMP_Text text = buttonObject.GetComponentInChildren<TMP_Text>(true);

        if (text == null)
        {
            GameObject textObject = new GameObject("Text (TMP)", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            textObject.layer = buttonObject.layer;
            textObject.transform.SetParent(buttonObject.transform, false);

            RectTransform textRect = textObject.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            text = textObject.GetComponent<TMP_Text>();
        }

        text.text = label;
        text.alignment = TextAlignmentOptions.Center;
        text.fontSize = 24f;
        text.color = isPrimary ? Color.black : Color.white;
        text.fontStyle = FontStyles.Bold;
        text.outlineColor = new Color32(0, 0, 0, 255);
        text.outlineWidth = isPrimary ? 0f : 0.18f;

        return button;
    }

    private static void ConfigurePanel(GameObject panel)
    {
        Image image = panel.GetComponent<Image>();

        if (image != null)
        {
            image.color = new Color(0.02f, 0.04f, 0.08f, 0.88f);
            EditorUtility.SetDirty(image);
        }
    }

    private static void SetButtonAction(Button button, Object target, string methodName)
    {
        button.onClick = new Button.ButtonClickedEvent();
        UnityAction action = System.Delegate.CreateDelegate(typeof(UnityAction), target, methodName) as UnityAction;
        UnityEventTools.AddPersistentListener(button.onClick, action);
        EditorUtility.SetDirty(button);
    }
}
