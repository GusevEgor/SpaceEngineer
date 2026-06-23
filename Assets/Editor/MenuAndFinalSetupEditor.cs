using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class MenuAndFinalSetupEditor
{
    private const string MainMenuPath = "Assets/MainMenu.unity";
    private const string FinalPath = "Assets/Final.unity";

    [MenuItem("Space Engineer/Setup Menu And Final")]
    public static void SetupMenuAndFinal()
    {
        CreateMainMenu();
        CreateFinalScene();
        Debug.Log("Menu and final setup completed.");
    }

    private static void CreateMainMenu()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        CreateCamera(new Color(0.02f, 0.03f, 0.06f, 1f));
        CreateBackground(new Color(0.035f, 0.045f, 0.08f, 1f));

        Canvas canvas = CreateCanvas();
        CreateText(canvas.transform, "Title", "Space Engineer", new Vector2(0f, 170f), new Vector2(820f, 82f), 56f, Color.white);
        CreateText(canvas.transform, "Controls", "A/D - move    Space - jump/thrust    E - interact\nArrow keys - gravity    Left Shift - slow world    R - restart    Esc - pause", new Vector2(0f, -178f), new Vector2(980f, 92f), 22f, new Color(0.82f, 0.9f, 1f, 1f));

        MainMenu mainMenu = new GameObject("MainMenuController").AddComponent<MainMenu>();
        Button startButton = CreateButton(canvas.transform, "StartButton", "Start", new Vector2(0f, 38f), true);
        Button exitButton = CreateButton(canvas.transform, "ExitButton", "Exit", new Vector2(0f, -34f), false);
        SetButtonAction(startButton, mainMenu, nameof(MainMenu.StartGame));
        SetButtonAction(exitButton, mainMenu, nameof(MainMenu.ExitGame));

        EditorSceneManager.SaveScene(scene, MainMenuPath);
    }

    private static void CreateFinalScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        CreateCamera(new Color(0.025f, 0.045f, 0.075f, 1f));
        CreateBackground(new Color(0.04f, 0.075f, 0.095f, 1f));

        Canvas canvas = CreateCanvas();
        CreateText(canvas.transform, "FinalTitle", "Station saved", new Vector2(0f, 130f), new Vector2(820f, 82f), 52f, Color.white);
        CreateText(canvas.transform, "FinalSubtitle", "All systems are stable", new Vector2(0f, 66f), new Vector2(760f, 56f), 26f, new Color(0.86f, 0.95f, 1f, 1f));

        FinalMenuController finalMenu = new GameObject("FinalMenuController").AddComponent<FinalMenuController>();
        Button playAgainButton = CreateButton(canvas.transform, "PlayAgainButton", "Play again", new Vector2(0f, -36f), true);
        Button mainMenuButton = CreateButton(canvas.transform, "MainMenuButton", "Main menu", new Vector2(0f, -108f), false);
        SetButtonAction(playAgainButton, finalMenu, nameof(FinalMenuController.PlayAgain));
        SetButtonAction(mainMenuButton, finalMenu, nameof(FinalMenuController.LoadMainMenu));

        EditorSceneManager.SaveScene(scene, FinalPath);
    }

    private static void CreateCamera(Color backgroundColor)
    {
        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 0f, -10f);

        Camera camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 5f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = backgroundColor;
        cameraObject.AddComponent<AudioListener>();
    }

    private static void CreateBackground(Color color)
    {
        GameObject background = new GameObject("Background");
        background.transform.position = new Vector3(0f, 0f, 2f);
        background.transform.localScale = new Vector3(24f, 14f, 1f);

        SpriteRenderer renderer = background.AddComponent<SpriteRenderer>();
        renderer.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        renderer.color = color;
        renderer.sortingOrder = -10;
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

        new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem), typeof(UnityEngine.EventSystems.StandaloneInputModule));
        return canvas;
    }

    private static TMP_Text CreateText(Transform parent, string name, string text, Vector2 position, Vector2 size, float fontSize, Color color)
    {
        GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);

        RectTransform rectTransform = textObject.GetComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.anchoredPosition = position;
        rectTransform.sizeDelta = size;

        TMP_Text label = textObject.GetComponent<TMP_Text>();
        label.text = text;
        label.alignment = TextAlignmentOptions.Center;
        label.fontSize = fontSize;
        label.fontStyle = FontStyles.Bold;
        label.color = color;
        label.enableAutoSizing = true;
        label.fontSizeMin = 14f;
        label.fontSizeMax = fontSize;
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
        rectTransform.sizeDelta = new Vector2(260f, 58f);

        Image image = buttonObject.GetComponent<Image>();
        image.color = primary ? Color.white : new Color(0.05f, 0.12f, 0.22f, 0.98f);

        TMP_Text label = CreateText(buttonObject.transform, "Text (TMP)", text, Vector2.zero, new Vector2(250f, 52f), 26f, primary ? Color.black : Color.white);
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
