using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class Level3SetupEditor
{
    private const string Level3Path = "Assets/Level3.unity";
    private const string GroundLayerName = "Ground";
    private const string PlayerLayerName = "Player";

    [MenuItem("Space Engineer/Setup Level3 Reactor")]
    public static void SetupLevel3Reactor()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        int groundLayer = EnsureLayer(GroundLayerName);
        int playerLayer = EnsureLayer(PlayerLayerName);

        CreateCamera();
        CreateBackground();
        CreateSolids(groundLayer);

        GameObject checkpoint = new GameObject("Checkpoint");
        checkpoint.transform.position = new Vector3(-8.2f, -2.65f, 0f);

        PlayerController player = CreatePlayer(playerLayer, groundLayer, checkpoint.transform.position);

        Canvas canvas = CreateCanvas();
        TMP_Text titleText = CreateText(canvas.transform, "LevelTitleText", "Level 3 - Reactor Overload", new Vector2(24f, -24f), new Vector2(620f, 48f), 26f, TextAlignmentOptions.TopLeft);
        TMP_Text objectiveText = CreateText(canvas.transform, "ObjectiveText", "Cooling valves: 0/3", new Vector2(24f, -76f), new Vector2(520f, 48f), 24f, TextAlignmentOptions.TopLeft);
        TMP_Text hintText = CreateText(canvas.transform, "HintText", "Hold Left Shift to slow mechanisms", new Vector2(24f, -128f), new Vector2(640f, 44f), 20f, TextAlignmentOptions.TopLeft);
        TMP_Text contextText = CreateText(canvas.transform, "ContextText", "", new Vector2(0f, -420f), new Vector2(760f, 56f), 28f, TextAlignmentOptions.Center);
        contextText.gameObject.SetActive(false);

        Image energyFill = CreateEnergyUi(canvas.transform);
        TMP_Text energyText = CreateText(canvas.transform, "SlowEnergyText", "Slow energy: 100%", new Vector2(24f, -182f), new Vector2(360f, 36f), 18f, TextAlignmentOptions.TopLeft);

        WorldTimeController worldTimeController = new GameObject("WorldTimeController").AddComponent<WorldTimeController>();
        SerializedObject serializedWorld = new SerializedObject(worldTimeController);
        serializedWorld.FindProperty("energyFill").objectReferenceValue = energyFill;
        serializedWorld.FindProperty("energyText").objectReferenceValue = energyText;
        serializedWorld.ApplyModifiedPropertiesWithoutUndo();

        GameObject completePanel = CreateCompletePanel(canvas.transform);
        SpriteRenderer reactorRenderer = CreateDecor("ReactorCore", new Vector3(19.5f, -2.45f, 0f), new Vector3(1.4f, 1.4f, 1f), new Color(1f, 0.25f, 0.18f, 1f), 5);
        SpriteRenderer consoleRenderer = CreateDecor("ReactorConsole", new Vector3(17.6f, -2.45f, 0f), new Vector3(0.85f, 0.85f, 1f), new Color(0.45f, 0.45f, 0.5f, 1f), 5);

        Level3Controller level3Controller = new GameObject("Level3Controller").AddComponent<Level3Controller>();
        SerializedObject serializedLevel = new SerializedObject(level3Controller);
        serializedLevel.FindProperty("requiredValves").intValue = 3;
        serializedLevel.FindProperty("objectiveText").objectReferenceValue = objectiveText;
        serializedLevel.FindProperty("contextText").objectReferenceValue = contextText;
        serializedLevel.FindProperty("reactorRenderer").objectReferenceValue = reactorRenderer;
        serializedLevel.FindProperty("consoleRenderer").objectReferenceValue = consoleRenderer;
        serializedLevel.FindProperty("completePanel").objectReferenceValue = completePanel;
        serializedLevel.FindProperty("worldTimeController").objectReferenceValue = worldTimeController;
        serializedLevel.ApplyModifiedPropertiesWithoutUndo();

        CreatePiston(new Vector3(-3.8f, -2.55f, 0f), level3Controller);
        CreatePiston(new Vector3(-1.1f, -2.55f, 0f), level3Controller);
        CreatePiston(new Vector3(1.6f, -2.55f, 0f), level3Controller);
        CreateMovingPlatform(new Vector3(6.5f, -2.75f, 0f));
        CreateBarrier(new Vector3(11.8f, -2.25f, 0f));
        CreateBarrier(new Vector3(14.2f, -2.25f, 0f));

        CreateValve("CoolingValve1", new Vector3(0.4f, -2.45f, 0f), level3Controller);
        CreateValve("CoolingValve2", new Vector3(8.9f, -2.45f, 0f), level3Controller);
        CreateValve("CoolingValve3", new Vector3(15.7f, -2.45f, 0f), level3Controller);
        CreateReactorConsoleTrigger(consoleRenderer.transform.position, level3Controller);

        CheckpointRespawn respawn = player.gameObject.AddComponent<CheckpointRespawn>();
        SerializedObject serializedRespawn = new SerializedObject(respawn);
        serializedRespawn.FindProperty("checkpoint").objectReferenceValue = checkpoint.transform;
        serializedRespawn.FindProperty("boundsMin").vector2Value = new Vector2(-10.5f, -6.2f);
        serializedRespawn.FindProperty("boundsMax").vector2Value = new Vector2(22.5f, 6.2f);
        serializedRespawn.ApplyModifiedPropertiesWithoutUndo();

        _ = titleText;
        _ = hintText;
        new GameObject("LevelInputController").AddComponent<LevelInputController>();

        EditorSceneManager.SaveScene(scene, Level3Path);
        EnsureSceneInBuildSettings(Level3Path, SceneFlowController.Level2Scene);
        Debug.Log("Level3 reactor setup completed.");
    }

    private static PlayerController CreatePlayer(int playerLayer, int groundLayer, Vector3 position)
    {
        GameObject playerObject = new GameObject("Player");
        playerObject.transform.position = position;
        playerObject.layer = playerLayer;

        Rigidbody2D rb = playerObject.AddComponent<Rigidbody2D>();
        rb.gravityScale = 1f;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        BoxCollider2D collider = playerObject.AddComponent<BoxCollider2D>();
        collider.size = new Vector2(0.7f, 1.1f);

        PlayerController player = playerObject.AddComponent<PlayerController>();
        GameObject visual = new GameObject("Visual");
        visual.transform.SetParent(playerObject.transform, false);
        SpriteRenderer renderer = visual.AddComponent<SpriteRenderer>();
        renderer.sprite = GetBuiltInSprite();
        renderer.color = new Color(0.85f, 0.92f, 1f, 1f);
        renderer.sortingOrder = 8;
        visual.transform.localScale = new Vector3(0.7f, 1.1f, 1f);

        SerializedObject serializedPlayer = new SerializedObject(player);
        serializedPlayer.FindProperty("speed").floatValue = 4.4f;
        serializedPlayer.FindProperty("jumpForce").floatValue = 7.5f;
        serializedPlayer.FindProperty("groundCheckRadius").floatValue = 0.22f;
        serializedPlayer.FindProperty("groundLayer").intValue = 1 << groundLayer;
        serializedPlayer.FindProperty("canFly").boolValue = false;
        serializedPlayer.FindProperty("groundCheckDistance").floatValue = 0.62f;
        serializedPlayer.FindProperty("visualRoot").objectReferenceValue = visual.transform;
        serializedPlayer.ApplyModifiedPropertiesWithoutUndo();

        CameraController cameraController = Object.FindFirstObjectByType<CameraController>();

        if (cameraController != null)
        {
            SerializedObject serializedCamera = new SerializedObject(cameraController);
            serializedCamera.FindProperty("player").objectReferenceValue = playerObject.transform;
            serializedCamera.FindProperty("followSmoothTime").floatValue = 0.1f;
            serializedCamera.ApplyModifiedPropertiesWithoutUndo();
        }

        return player;
    }

    private static void CreateSolids(int groundLayer)
    {
        CreateSolid("Floor", new Vector2(6f, -3.4f), new Vector2(32f, 0.35f), groundLayer);
        CreateSolid("Ceiling", new Vector2(6f, 3.4f), new Vector2(32f, 0.35f), groundLayer);
        CreateSolid("LeftWall", new Vector2(-9.8f, 0f), new Vector2(0.35f, 7.1f), groundLayer);
        CreateSolid("RightWall", new Vector2(21.8f, 0f), new Vector2(0.35f, 7.1f), groundLayer);
        CreateSolid("PistonWarningFloor", new Vector2(-1.1f, -3.05f), new Vector2(6.4f, 0.18f), groundLayer);
        CreateSolid("PlatformStart", new Vector2(4.2f, -2.25f), new Vector2(2f, 0.35f), groundLayer);
        CreateSolid("PlatformEnd", new Vector2(9.2f, -2.25f), new Vector2(2f, 0.35f), groundLayer);
        CreateSolid("BarrierSection", new Vector2(13.2f, -2.25f), new Vector2(5f, 0.35f), groundLayer);
        CreateSolid("ReactorDeck", new Vector2(18.7f, -2.25f), new Vector2(4.6f, 0.35f), groundLayer);
    }

    private static GameObject CreateSolid(string name, Vector2 position, Vector2 size, int layer)
    {
        GameObject obj = new GameObject(name);
        obj.transform.position = position;
        obj.layer = layer;

        SpriteRenderer renderer = obj.AddComponent<SpriteRenderer>();
        renderer.sprite = GetBuiltInSprite();
        renderer.color = new Color(0.18f, 0.22f, 0.3f, 1f);
        renderer.sortingOrder = 1;
        obj.transform.localScale = new Vector3(size.x, size.y, 1f);

        obj.AddComponent<BoxCollider2D>().size = Vector2.one;
        return obj;
    }

    private static void CreatePiston(Vector3 position, Level3Controller controller)
    {
        GameObject piston = new GameObject("FastPiston");
        piston.transform.position = position;

        SpriteRenderer rod = CreateDecor("PistonRod", position + new Vector3(0.6f, 0f, 0f), new Vector3(1.2f, 0.18f, 1f), new Color(0.8f, 0.85f, 0.9f, 1f), 4);
        rod.transform.SetParent(piston.transform, true);

        SpriteRenderer head = CreateDecor("PistonImpactHead", position + new Vector3(1.35f, 0f, 0f), new Vector3(0.55f, 1f, 1f), new Color(1f, 0.15f, 0.1f, 1f), 6);
        head.transform.SetParent(piston.transform, true);
        BoxCollider2D hazard = head.gameObject.AddComponent<BoxCollider2D>();
        hazard.isTrigger = true;
        head.gameObject.AddComponent<DamageZone>();

        PistonHazard pistonHazard = piston.AddComponent<PistonHazard>();
        SerializedObject serialized = new SerializedObject(pistonHazard);
        serialized.FindProperty("impactHead").objectReferenceValue = head.transform;
        serialized.FindProperty("rod").objectReferenceValue = rod.transform;
        serialized.FindProperty("speed").floatValue = 2.8f;
        serialized.ApplyModifiedPropertiesWithoutUndo();

        _ = controller;
    }

    private static void CreateMovingPlatform(Vector3 position)
    {
        GameObject platform = new GameObject("ReactorMovingPlatform");
        platform.transform.position = position;
        platform.layer = LayerMask.NameToLayer(GroundLayerName);

        SpriteRenderer renderer = platform.AddComponent<SpriteRenderer>();
        renderer.sprite = GetBuiltInSprite();
        renderer.color = new Color(0.25f, 0.65f, 1f, 1f);
        renderer.sortingOrder = 5;
        platform.transform.localScale = new Vector3(1.6f, 0.28f, 1f);

        platform.AddComponent<BoxCollider2D>().size = Vector2.one;
        platform.AddComponent<Rigidbody2D>();
        WorldTimedMover mover = platform.AddComponent<WorldTimedMover>();
        SerializedObject serialized = new SerializedObject(mover);
        serialized.FindProperty("localOffset").vector3Value = new Vector3(3.3f, 0f, 0f);
        serialized.FindProperty("speed").floatValue = 1.3f;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void CreateBarrier(Vector3 position)
    {
        GameObject barrier = new GameObject("EnergyBarrier");
        barrier.transform.position = position;

        SpriteRenderer beam = CreateDecor("Beam", position + new Vector3(0f, 1f, 0f), new Vector3(0.28f, 2.2f, 1f), new Color(1f, 0.2f, 0.12f, 0.8f), 6);
        beam.transform.SetParent(barrier.transform, true);
        BoxCollider2D hazard = beam.gameObject.AddComponent<BoxCollider2D>();
        hazard.isTrigger = true;
        beam.gameObject.AddComponent<DamageZone>();

        EnergyBarrier energyBarrier = barrier.AddComponent<EnergyBarrier>();
        SerializedObject serialized = new SerializedObject(energyBarrier);
        serialized.FindProperty("beam").objectReferenceValue = beam.gameObject;
        serialized.FindProperty("hazardCollider").objectReferenceValue = hazard;
        serialized.FindProperty("onDuration").floatValue = 0.55f;
        serialized.FindProperty("offDuration").floatValue = 0.45f;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void CreateValve(string name, Vector3 position, Level3Controller controller)
    {
        SpriteRenderer renderer = CreateDecor(name, position, new Vector3(0.65f, 0.65f, 1f), new Color(0.9f, 0.25f, 0.18f, 1f), 7);
        CircleCollider2D trigger = renderer.gameObject.AddComponent<CircleCollider2D>();
        trigger.isTrigger = true;
        trigger.radius = 0.9f;

        CoolingValve valve = renderer.gameObject.AddComponent<CoolingValve>();
        SerializedObject serialized = new SerializedObject(valve);
        serialized.FindProperty("controller").objectReferenceValue = controller;
        serialized.FindProperty("spriteRenderer").objectReferenceValue = renderer;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void CreateReactorConsoleTrigger(Vector3 position, Level3Controller controller)
    {
        GameObject triggerObject = new GameObject("ReactorConsoleTrigger");
        triggerObject.transform.position = position;
        CircleCollider2D trigger = triggerObject.AddComponent<CircleCollider2D>();
        trigger.isTrigger = true;
        trigger.radius = 1f;

        ReactorConsole console = triggerObject.AddComponent<ReactorConsole>();
        SerializedObject serialized = new SerializedObject(console);
        serialized.FindProperty("controller").objectReferenceValue = controller;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static SpriteRenderer CreateDecor(string name, Vector3 position, Vector3 scale, Color color, int sortingOrder)
    {
        GameObject obj = new GameObject(name);
        obj.transform.position = position;
        obj.transform.localScale = scale;
        SpriteRenderer renderer = obj.AddComponent<SpriteRenderer>();
        renderer.sprite = GetBuiltInSprite();
        renderer.color = color;
        renderer.sortingOrder = sortingOrder;
        return renderer;
    }

    private static void CreateCamera()
    {
        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 0f, -10f);

        Camera camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 4.7f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.02f, 0.025f, 0.04f, 1f);

        cameraObject.AddComponent<AudioListener>();
        cameraObject.AddComponent<CameraController>();
    }

    private static void CreateBackground()
    {
        CreateDecor("Background", new Vector3(6f, 0f, 3f), new Vector3(26f, 14f, 1f), new Color(0.035f, 0.045f, 0.075f, 1f), -10);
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

    private static TMP_Text CreateText(Transform parent, string name, string text, Vector2 position, Vector2 size, float fontSize, TextAlignmentOptions alignment)
    {
        GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);

        RectTransform rectTransform = textObject.GetComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0f, 1f);
        rectTransform.anchorMax = new Vector2(0f, 1f);
        rectTransform.pivot = new Vector2(0f, 1f);
        rectTransform.anchoredPosition = position;
        rectTransform.sizeDelta = size;

        TMP_Text label = textObject.GetComponent<TMP_Text>();
        label.text = text;
        label.fontSize = fontSize;
        label.color = Color.white;
        label.alignment = alignment;
        label.enableAutoSizing = true;
        label.fontSizeMin = 14f;
        label.fontSizeMax = fontSize;
        label.outlineColor = Color.black;
        label.outlineWidth = 0.12f;
        return label;
    }

    private static Image CreateEnergyUi(Transform parent)
    {
        GameObject frame = new GameObject("SlowEnergyFrame", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        frame.transform.SetParent(parent, false);
        RectTransform frameRect = frame.GetComponent<RectTransform>();
        frameRect.anchorMin = new Vector2(0f, 1f);
        frameRect.anchorMax = new Vector2(0f, 1f);
        frameRect.pivot = new Vector2(0f, 1f);
        frameRect.anchoredPosition = new Vector2(24f, -218f);
        frameRect.sizeDelta = new Vector2(280f, 22f);
        frame.GetComponent<Image>().color = new Color(0.02f, 0.04f, 0.08f, 0.95f);

        GameObject fill = new GameObject("SlowEnergyFill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        fill.transform.SetParent(frame.transform, false);
        RectTransform fillRect = fill.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = new Vector2(3f, 3f);
        fillRect.offsetMax = new Vector2(-3f, -3f);
        Image image = fill.GetComponent<Image>();
        image.color = new Color(0.25f, 0.85f, 1f, 1f);
        image.type = Image.Type.Filled;
        image.fillMethod = Image.FillMethod.Horizontal;
        return image;
    }

    private static GameObject CreateCompletePanel(Transform canvas)
    {
        GameObject panel = new GameObject("LevelCompletePanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(LevelCompleteUI));
        panel.transform.SetParent(canvas, false);
        panel.SetActive(false);

        RectTransform rectTransform = panel.GetComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.sizeDelta = new Vector2(560f, 340f);

        panel.GetComponent<Image>().color = new Color(0.02f, 0.04f, 0.08f, 0.9f);
        TMP_Text completeText = CreateCenteredText(panel.transform, "LevelCompleteText", "Reactor stabilized", new Vector2(0f, 95f), 36f);
        LevelCompleteUI ui = panel.GetComponent<LevelCompleteUI>();

        SerializedObject serializedUI = new SerializedObject(ui);
        serializedUI.FindProperty("nextSceneName").stringValue = SceneFlowController.FinalScene;
        serializedUI.FindProperty("completeText").objectReferenceValue = completeText;
        serializedUI.ApplyModifiedPropertiesWithoutUndo();

        Button continueButton = CreatePanelButton(panel.transform, "ContinueButton", "Continue", new Vector2(0f, 15f), true);
        Button restartButton = CreatePanelButton(panel.transform, "RestartButton", "Restart", new Vector2(0f, -55f), false);
        Button menuButton = CreatePanelButton(panel.transform, "MainMenuButton", "Main menu", new Vector2(0f, -125f), false);
        SetButtonAction(continueButton, ui, nameof(LevelCompleteUI.LoadNextLevel));
        SetButtonAction(restartButton, ui, nameof(LevelCompleteUI.RestartLevel));
        SetButtonAction(menuButton, ui, nameof(LevelCompleteUI.LoadMainMenu));
        return panel;
    }

    private static TMP_Text CreateCenteredText(Transform parent, string name, string text, Vector2 position, float fontSize)
    {
        GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);
        RectTransform rectTransform = textObject.GetComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.anchoredPosition = position;
        rectTransform.sizeDelta = new Vector2(520f, 90f);

        TMP_Text label = textObject.GetComponent<TMP_Text>();
        label.text = text;
        label.fontSize = fontSize;
        label.fontStyle = FontStyles.Bold;
        label.color = Color.white;
        label.alignment = TextAlignmentOptions.Center;
        label.enableAutoSizing = true;
        label.fontSizeMin = 20f;
        label.fontSizeMax = fontSize;
        return label;
    }

    private static Button CreatePanelButton(Transform parent, string name, string text, Vector2 position, bool primary)
    {
        GameObject buttonObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);
        RectTransform rectTransform = buttonObject.GetComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.anchoredPosition = position;
        rectTransform.sizeDelta = new Vector2(240f, 54f);
        buttonObject.GetComponent<Image>().color = primary ? Color.white : new Color(0.05f, 0.12f, 0.22f, 0.98f);

        TMP_Text label = CreateCenteredText(buttonObject.transform, "Text (TMP)", text, Vector2.zero, 24f);
        label.rectTransform.anchorMin = Vector2.zero;
        label.rectTransform.anchorMax = Vector2.one;
        label.rectTransform.offsetMin = Vector2.zero;
        label.rectTransform.offsetMax = Vector2.zero;
        label.color = primary ? Color.black : Color.white;
        return buttonObject.GetComponent<Button>();
    }

    private static void SetButtonAction(Button button, Object target, string methodName)
    {
        button.onClick = new Button.ButtonClickedEvent();
        UnityEngine.Events.UnityAction action = System.Delegate.CreateDelegate(typeof(UnityEngine.Events.UnityAction), target, methodName) as UnityEngine.Events.UnityAction;
        UnityEditor.Events.UnityEventTools.AddPersistentListener(button.onClick, action);
        EditorUtility.SetDirty(button);
    }

    private static Sprite GetBuiltInSprite()
    {
        return AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
    }

    private static int EnsureLayer(string layerName)
    {
        int existingLayer = LayerMask.NameToLayer(layerName);

        if (existingLayer >= 0)
            return existingLayer;

        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty layers = tagManager.FindProperty("layers");

        for (int i = 8; i < layers.arraySize; i++)
        {
            SerializedProperty layer = layers.GetArrayElementAtIndex(i);

            if (!string.IsNullOrEmpty(layer.stringValue))
                continue;

            layer.stringValue = layerName;
            tagManager.ApplyModifiedProperties();
            return i;
        }

        return 0;
    }

    private static void EnsureSceneInBuildSettings(string scenePath, string afterSceneName)
    {
        List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        scenes.RemoveAll(scene => scene.path == scenePath);

        int insertIndex = scenes.FindIndex(scene => scene.path.EndsWith(afterSceneName + ".unity"));

        if (insertIndex < 0)
            scenes.Add(new EditorBuildSettingsScene(scenePath, true));
        else
            scenes.Insert(insertIndex + 1, new EditorBuildSettingsScene(scenePath, true));

        EditorBuildSettings.scenes = scenes.ToArray();
    }
}
