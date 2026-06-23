using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class SceneFlowSetupEditor
{
    private const string MainMenuPath = "Assets/MainMenu.unity";
    private const string Level1Path = "Assets/Level1.unity";
    private const string Level2Path = "Assets/Level2.unity";
    private const string Level3Path = "Assets/Level3.unity";
    private const string FinalPath = "Assets/Final.unity";

    [MenuItem("Space Engineer/Setup Scene Flow")]
    public static void SetupSceneFlow()
    {
        CreatePlaceholderLevel(Level2Path, "Level 2", "Gravity systems offline", SceneFlowController.Level3Scene);
        CreatePlaceholderLevel(Level3Path, "Level 3", "Reactor overload", SceneFlowController.FinalScene);
        CreateFinalScene();
        ConfigureLevel1NextScene();
        ConfigureBuildSettings();

        Debug.Log("Scene flow setup completed.");
    }

    private static void CreatePlaceholderLevel(string path, string title, string objective, string nextSceneName)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Camera camera = CreateCamera();
        CreateBackground(new Color(0.03f, 0.05f, 0.08f, 1f));

        Canvas canvas = CreateCanvas();
        CreateText(canvas.transform, "LevelTitle", title, new Vector2(0f, 145f), 44f, Color.white);
        CreateText(canvas.transform, "ObjectiveText", objective, new Vector2(0f, 82f), 26f, new Color(0.85f, 0.9f, 1f, 1f));

        GameObject panel = CreatePanel(canvas.transform, "LevelCompletePanel", new Vector2(0f, -50f), new Vector2(460f, 240f));
        LevelCompleteUI levelCompleteUI = panel.AddComponent<LevelCompleteUI>();
        TMP_Text completeText = CreateText(panel.transform, "LevelCompleteText", title + " ready", new Vector2(0f, 65f), 34f, Color.white);

        SerializedObject serializedUI = new SerializedObject(levelCompleteUI);
        serializedUI.FindProperty("nextSceneName").stringValue = nextSceneName;
        serializedUI.FindProperty("completeText").objectReferenceValue = completeText;
        serializedUI.ApplyModifiedPropertiesWithoutUndo();

        Button continueButton = CreateButton(panel.transform, "ContinueButton", "Continue", new Vector2(0f, 5f), true);
        Button restartButton = CreateButton(panel.transform, "RestartButton", "Restart", new Vector2(0f, -55f), false);
        Button menuButton = CreateButton(panel.transform, "MainMenuButton", "Main menu", new Vector2(0f, -115f), false);

        SetButtonAction(continueButton, levelCompleteUI, nameof(LevelCompleteUI.LoadNextLevel));
        SetButtonAction(restartButton, levelCompleteUI, nameof(LevelCompleteUI.RestartLevel));
        SetButtonAction(menuButton, levelCompleteUI, nameof(LevelCompleteUI.LoadMainMenu));

        GameObject inputController = new GameObject("LevelInputController");
        inputController.AddComponent<LevelInputController>();

        _ = camera;
        EditorSceneManager.SaveScene(scene, path);
    }

    private static void CreateFinalScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        CreateCamera();
        CreateBackground(new Color(0.04f, 0.06f, 0.1f, 1f));

        Canvas canvas = CreateCanvas();
        CreateText(canvas.transform, "FinalTitle", "Station saved", new Vector2(0f, 120f), 48f, Color.white);
        CreateText(canvas.transform, "FinalSubtitle", "All systems are stable", new Vector2(0f, 58f), 26f, new Color(0.85f, 0.9f, 1f, 1f));

        GameObject controllerObject = new GameObject("FinalMenuController");
        FinalMenuController finalMenu = controllerObject.AddComponent<FinalMenuController>();

        Button playAgainButton = CreateButton(canvas.transform, "PlayAgainButton", "Play again", new Vector2(0f, -30f), true);
        Button mainMenuButton = CreateButton(canvas.transform, "MainMenuButton", "Main menu", new Vector2(0f, -95f), false);

        SetButtonAction(playAgainButton, finalMenu, nameof(FinalMenuController.PlayAgain));
        SetButtonAction(mainMenuButton, finalMenu, nameof(FinalMenuController.LoadMainMenu));

        EditorSceneManager.SaveScene(scene, FinalPath);
    }

    private static void ConfigureLevel1NextScene()
    {
        Scene scene = EditorSceneManager.OpenScene(Level1Path, OpenSceneMode.Single);
        GameObject winPanel = GameObject.Find("WinPanel");

        if (winPanel == null)
            return;

        LevelCompleteUI levelCompleteUI = winPanel.GetComponent<LevelCompleteUI>();

        if (levelCompleteUI == null)
            levelCompleteUI = winPanel.AddComponent<LevelCompleteUI>();

        TMP_Text completeText = GameObject.Find("LevelCompleteText")?.GetComponent<TMP_Text>();

        SerializedObject serializedUI = new SerializedObject(levelCompleteUI);
        serializedUI.FindProperty("nextSceneName").stringValue = SceneFlowController.Level2Scene;
        serializedUI.FindProperty("completeText").objectReferenceValue = completeText;
        serializedUI.ApplyModifiedPropertiesWithoutUndo();

        if (Object.FindFirstObjectByType<LevelInputController>() == null)
            new GameObject("LevelInputController").AddComponent<LevelInputController>();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    private static void ConfigureBuildSettings()
    {
        string[] paths =
        {
            "Assets/Scenes/SampleScene.unity",
            MainMenuPath,
            Level1Path,
            Level2Path,
            Level3Path,
            FinalPath
        };

        List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>();

        foreach (string path in paths)
        {
            bool enabled = path != "Assets/Scenes/SampleScene.unity";
            scenes.Add(new EditorBuildSettingsScene(path, enabled));
        }

        EditorBuildSettings.scenes = scenes.ToArray();
    }

    private static Camera CreateCamera()
    {
        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 0f, -10f);
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 5f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.02f, 0.03f, 0.06f, 1f);
        cameraObject.AddComponent<AudioListener>();
        return camera;
    }

    private static void CreateBackground(Color color)
    {
        GameObject background = GameObject.CreatePrimitive(PrimitiveType.Quad);
        background.name = "Background";
        background.transform.position = new Vector3(0f, 0f, 0f);
        background.transform.localScale = new Vector3(24f, 14f, 1f);

        Renderer renderer = background.GetComponent<Renderer>();

        if (renderer != null)
            renderer.sharedMaterial = new Material(Shader.Find("Sprites/Default")) { color = color };

        Object.DestroyImmediate(background.GetComponent<Collider>());
    }

    private static Canvas CreateCanvas()
    {
        GameObject canvasObject = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject eventSystem = new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem), typeof(UnityEngine.EventSystems.StandaloneInputModule));
        _ = eventSystem;

        return canvas;
    }

    private static GameObject CreatePanel(Transform parent, string name, Vector2 position, Vector2 size)
    {
        GameObject panel = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panel.transform.SetParent(parent, false);

        RectTransform rectTransform = panel.GetComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.anchoredPosition = position;
        rectTransform.sizeDelta = size;

        Image image = panel.GetComponent<Image>();
        image.color = new Color(0.02f, 0.04f, 0.08f, 0.88f);

        return panel;
    }

    private static TMP_Text CreateText(Transform parent, string name, string text, Vector2 position, float fontSize, Color color)
    {
        GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);

        RectTransform rectTransform = textObject.GetComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.anchoredPosition = position;
        rectTransform.sizeDelta = new Vector2(760f, 72f);

        TMP_Text label = textObject.GetComponent<TMP_Text>();
        label.text = text;
        label.alignment = TextAlignmentOptions.Center;
        label.fontSize = fontSize;
        label.color = color;
        label.enableAutoSizing = true;
        label.fontSizeMin = 18f;
        label.fontSizeMax = fontSize;
        label.fontStyle = FontStyles.Bold;
        label.outlineColor = Color.black;
        label.outlineWidth = 0.15f;

        return label;
    }

    private static Button CreateButton(Transform parent, string name, string text, Vector2 position, bool primary)
    {
        GameObject buttonObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);

        RectTransform rectTransform = buttonObject.GetComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.anchoredPosition = position;
        rectTransform.sizeDelta = new Vector2(240f, 50f);

        Image image = buttonObject.GetComponent<Image>();
        image.color = primary ? Color.white : new Color(0.05f, 0.12f, 0.22f, 0.98f);

        TMP_Text label = CreateText(buttonObject.transform, "Text (TMP)", text, Vector2.zero, 24f, primary ? Color.black : Color.white);
        RectTransform labelRect = label.rectTransform;
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;
        label.outlineWidth = primary ? 0f : 0.15f;

        return buttonObject.GetComponent<Button>();
    }

    private static void SetButtonAction(Button button, Object target, string methodName)
    {
        button.onClick = new Button.ButtonClickedEvent();
        UnityAction action = System.Delegate.CreateDelegate(typeof(UnityAction), target, methodName) as UnityAction;
        UnityEventTools.AddPersistentListener(button.onClick, action);
        EditorUtility.SetDirty(button);
    }
}
