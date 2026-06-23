using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class Level2GravitySetupEditor
{
    private const string Level2Path = "Assets/Level2.unity";
    private const string GroundLayerName = "Ground";
    private const string PlayerLayerName = "Player";

    [MenuItem("Space Engineer/Setup Level2 Gravity Test")]
    public static void SetupLevel2GravityTest()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        int groundLayer = EnsureLayer(GroundLayerName);
        int playerLayer = LayerMask.NameToLayer(PlayerLayerName);

        CreateCamera();
        CreateBackground();

        GameObject checkpoint = new GameObject("Checkpoint");
        checkpoint.transform.position = new Vector3(-5f, -2.8f, 0f);

        PlayerController player = CreatePlayer(playerLayer, groundLayer, checkpoint.transform.position);
        CreateCrate(new Vector3(9.2f, -2.65f, 0f));
        CreateLevelGeometry(groundLayer);

        Canvas canvas = CreateCanvas();
        TMP_Text directionText = CreateText(canvas.transform, "GravityDirectionText", "Gravity: Down", new Vector2(24f, -24f), new Vector2(360f, 52f), 28f, TextAlignmentOptions.TopLeft);
        TMP_Text hintText = CreateText(canvas.transform, "GravityHintText", "Arrow keys: change gravity", new Vector2(24f, -76f), new Vector2(520f, 52f), 22f, TextAlignmentOptions.TopLeft);
        TMP_Text objectiveText = CreateText(canvas.transform, "ObjectiveText", "Gravity stabilizers: 0/3", new Vector2(24f, -128f), new Vector2(520f, 52f), 24f, TextAlignmentOptions.TopLeft);
        TMP_Text contextText = CreateText(canvas.transform, "ContextText", "", new Vector2(0f, -420f), new Vector2(760f, 56f), 28f, TextAlignmentOptions.Center);
        contextText.gameObject.SetActive(false);

        GravityController gravityController = new GameObject("GravityController").AddComponent<GravityController>();
        SerializedObject serializedGravity = new SerializedObject(gravityController);
        serializedGravity.FindProperty("currentDirection").enumValueIndex = (int)GravityDirection.Down;
        serializedGravity.FindProperty("gravityStrength").floatValue = 9.81f;
        serializedGravity.FindProperty("directionText").objectReferenceValue = directionText;
        serializedGravity.FindProperty("hintText").objectReferenceValue = hintText;
        serializedGravity.ApplyModifiedPropertiesWithoutUndo();

        GameObject exitDoor = CreateDoor(groundLayer);
        BoxCollider2D exitDoorCollider = exitDoor.GetComponent<BoxCollider2D>();
        GameObject completePanel = CreateCompletePanel(canvas.transform);

        Level2Controller level2Controller = new GameObject("Level2Controller").AddComponent<Level2Controller>();
        SerializedObject serializedLevel = new SerializedObject(level2Controller);
        serializedLevel.FindProperty("requiredStabilizers").intValue = 3;
        serializedLevel.FindProperty("objectiveText").objectReferenceValue = objectiveText;
        serializedLevel.FindProperty("contextText").objectReferenceValue = contextText;
        serializedLevel.FindProperty("exitDoor").objectReferenceValue = exitDoor;
        serializedLevel.FindProperty("exitDoorCollider").objectReferenceValue = exitDoorCollider;
        serializedLevel.FindProperty("completePanel").objectReferenceValue = completePanel;
        serializedLevel.FindProperty("completeMessage").stringValue = "Artificial gravity restored";
        serializedLevel.ApplyModifiedPropertiesWithoutUndo();

        CreateStabilizer("Stabilizer1", new Vector3(-1.4f, -2.55f, 0f), level2Controller);
        CreateStabilizer("Stabilizer2", new Vector3(4.85f, 2.45f, 0f), level2Controller);
        CreateStabilizer("Stabilizer3", new Vector3(10.2f, -2.55f, 0f), level2Controller);
        CreateExitZone(new Vector3(18.2f, -2.3f, 0f), level2Controller);

        CheckpointRespawn respawn = player.gameObject.AddComponent<CheckpointRespawn>();
        SerializedObject serializedRespawn = new SerializedObject(respawn);
        serializedRespawn.FindProperty("checkpoint").objectReferenceValue = checkpoint.transform;
        serializedRespawn.FindProperty("gravityController").objectReferenceValue = gravityController;
        serializedRespawn.FindProperty("checkpointGravity").enumValueIndex = (int)GravityDirection.Down;
        serializedRespawn.FindProperty("boundsMin").vector2Value = new Vector2(-9.5f, -6.4f);
        serializedRespawn.FindProperty("boundsMax").vector2Value = new Vector2(21.5f, 6.4f);
        serializedRespawn.ApplyModifiedPropertiesWithoutUndo();

        new GameObject("LevelInputController").AddComponent<LevelInputController>();

        EditorSceneManager.SaveScene(scene, Level2Path);
        EnsureSceneInBuildSettings(Level2Path, SceneFlowController.Level1Scene);

        Debug.Log("Level2 gravity test setup completed.");
    }

    private static PlayerController CreatePlayer(int playerLayer, int groundLayer, Vector3 position)
    {
        GameObject playerObject = new GameObject("Player");
        playerObject.transform.position = position;

        if (playerLayer >= 0)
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
        renderer.sortingOrder = 5;
        visual.transform.localScale = new Vector3(0.7f, 1.1f, 1f);

        SerializedObject serializedPlayer = new SerializedObject(player);
        serializedPlayer.FindProperty("speed").floatValue = 4.2f;
        serializedPlayer.FindProperty("jumpForce").floatValue = 7.5f;
        serializedPlayer.FindProperty("groundCheckRadius").floatValue = 0.22f;
        serializedPlayer.FindProperty("groundLayer").intValue = 1 << groundLayer;
        serializedPlayer.FindProperty("coyoteTime").floatValue = 0.1f;
        serializedPlayer.FindProperty("jumpBufferTime").floatValue = 0.1f;
        serializedPlayer.FindProperty("canFly").boolValue = false;
        serializedPlayer.FindProperty("groundCheckDistance").floatValue = 0.62f;
        serializedPlayer.FindProperty("visualRoot").objectReferenceValue = visual.transform;
        serializedPlayer.ApplyModifiedPropertiesWithoutUndo();

        CameraController cameraController = Object.FindFirstObjectByType<CameraController>();

        if (cameraController != null)
        {
            SerializedObject serializedCamera = new SerializedObject(cameraController);
            serializedCamera.FindProperty("player").objectReferenceValue = playerObject.transform;
            serializedCamera.FindProperty("followSmoothTime").floatValue = 0.12f;
            serializedCamera.ApplyModifiedPropertiesWithoutUndo();
        }

        return player;
    }

    private static void CreateCrate(Vector3 position)
    {
        GameObject crate = new GameObject("GravityCrate");
        crate.transform.position = position;

        SpriteRenderer renderer = crate.AddComponent<SpriteRenderer>();
        renderer.sprite = GetBuiltInSprite();
        renderer.color = new Color(0.85f, 0.62f, 0.28f, 1f);
        renderer.sortingOrder = 4;
        crate.transform.localScale = new Vector3(0.8f, 0.8f, 1f);

        Rigidbody2D rb = crate.AddComponent<Rigidbody2D>();
        rb.gravityScale = 1f;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        BoxCollider2D collider = crate.AddComponent<BoxCollider2D>();
        collider.size = Vector2.one;
    }

    private static void CreateLevelGeometry(int groundLayer)
    {
        CreateSolid("Floor", new Vector2(6f, -3.4f), new Vector2(25.5f, 0.35f), groundLayer);
        CreateSolid("Ceiling", new Vector2(6f, 3.4f), new Vector2(25.5f, 0.35f), groundLayer);
        CreateSolid("LeftWall", new Vector2(-6.6f, 0f), new Vector2(0.35f, 7.1f), groundLayer);
        CreateSolid("Room1RightWall", new Vector2(0f, -2.2f), new Vector2(0.35f, 2.4f), groundLayer);
        CreateSolid("ShaftLeftWallLower", new Vector2(3.5f, -1.15f), new Vector2(0.35f, 2.9f), groundLayer);
        CreateSolid("ShaftLeftWallUpper", new Vector2(3.5f, 2.75f), new Vector2(0.35f, 1.3f), groundLayer);
        CreateSolid("ShaftRightWall", new Vector2(6.2f, 0.6f), new Vector2(0.35f, 5.6f), groundLayer);
        CreateSolid("CeilingPathBlock", new Vector2(8.8f, 1.15f), new Vector2(2.4f, 0.35f), groundLayer);
        CreateSolid("CrateRoomDivider", new Vector2(12.6f, -1.5f), new Vector2(0.35f, 3.8f), groundLayer);
        CreateSolid("ExitWall", new Vector2(18.8f, 0f), new Vector2(0.35f, 7.1f), groundLayer);
        CreateSolid("Room1Platform", new Vector2(-3.2f, -1.45f), new Vector2(2.4f, 0.35f), groundLayer);
        CreateSolid("ShaftStep", new Vector2(4.85f, 0.25f), new Vector2(2.7f, 0.35f), groundLayer);
        CreateSolid("CrateRoomPlate", new Vector2(10.2f, -1.65f), new Vector2(2.8f, 0.35f), groundLayer);
    }

    private static GameObject CreateSolid(string name, Vector2 position, Vector2 size, int layer)
    {
        GameObject obj = new GameObject(name);
        obj.transform.position = position;
        obj.layer = layer;

        SpriteRenderer renderer = obj.AddComponent<SpriteRenderer>();
        renderer.sprite = GetBuiltInSprite();
        renderer.color = new Color(0.18f, 0.24f, 0.34f, 1f);
        renderer.sortingOrder = 1;
        obj.transform.localScale = new Vector3(size.x, size.y, 1f);

        BoxCollider2D collider = obj.AddComponent<BoxCollider2D>();
        collider.size = Vector2.one;

        return obj;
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
        camera.backgroundColor = new Color(0.02f, 0.03f, 0.06f, 1f);

        cameraObject.AddComponent<AudioListener>();
        cameraObject.AddComponent<CameraController>();
    }

    private static void CreateBackground()
    {
        GameObject background = new GameObject("Background");
        background.transform.position = new Vector3(0f, 0f, 3f);
        background.transform.localScale = new Vector3(18f, 10f, 1f);

        SpriteRenderer renderer = background.AddComponent<SpriteRenderer>();
        renderer.sprite = GetBuiltInSprite();
        renderer.color = new Color(0.04f, 0.06f, 0.1f, 1f);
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
        label.fontSizeMin = 16f;
        label.fontSizeMax = fontSize;
        label.outlineColor = Color.black;
        label.outlineWidth = 0.12f;

        return label;
    }

    private static void CreateStabilizer(string name, Vector3 position, Level2Controller controller)
    {
        GameObject stabilizer = new GameObject(name);
        stabilizer.transform.position = position;

        SpriteRenderer renderer = stabilizer.AddComponent<SpriteRenderer>();
        renderer.sprite = GetBuiltInSprite();
        renderer.color = new Color(0.25f, 0.55f, 1f, 1f);
        renderer.sortingOrder = 6;
        stabilizer.transform.localScale = new Vector3(0.7f, 0.7f, 1f);

        CircleCollider2D trigger = stabilizer.AddComponent<CircleCollider2D>();
        trigger.isTrigger = true;
        trigger.radius = 1.1f;

        GravityStabilizer gravityStabilizer = stabilizer.AddComponent<GravityStabilizer>();
        SerializedObject serialized = new SerializedObject(gravityStabilizer);
        serialized.FindProperty("controller").objectReferenceValue = controller;
        serialized.FindProperty("spriteRenderer").objectReferenceValue = renderer;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static GameObject CreateDoor(int groundLayer)
    {
        GameObject door = CreateSolid("ExitDoor", new Vector2(16.5f, -1.55f), new Vector2(0.55f, 3.7f), groundLayer);
        SpriteRenderer renderer = door.GetComponent<SpriteRenderer>();

        if (renderer != null)
            renderer.color = new Color(0.9f, 0.25f, 0.25f, 1f);

        return door;
    }

    private static void CreateExitZone(Vector3 position, Level2Controller controller)
    {
        GameObject exit = new GameObject("Level2ExitZone");
        exit.transform.position = position;

        BoxCollider2D trigger = exit.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;
        trigger.size = new Vector2(1.2f, 3.8f);

        Level2ExitZone exitZone = exit.AddComponent<Level2ExitZone>();
        SerializedObject serialized = new SerializedObject(exitZone);
        serialized.FindProperty("controller").objectReferenceValue = controller;
        serialized.ApplyModifiedPropertiesWithoutUndo();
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
        rectTransform.anchoredPosition = Vector2.zero;
        rectTransform.sizeDelta = new Vector2(560f, 340f);

        Image image = panel.GetComponent<Image>();
        image.color = new Color(0.02f, 0.04f, 0.08f, 0.9f);

        TMP_Text completeText = CreateCenteredPanelText(panel.transform, "LevelCompleteText", "Artificial gravity restored", new Vector2(0f, 95f), 36f);

        LevelCompleteUI ui = panel.GetComponent<LevelCompleteUI>();
        SerializedObject serializedUI = new SerializedObject(ui);
        serializedUI.FindProperty("nextSceneName").stringValue = SceneFlowController.Level3Scene;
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

    private static TMP_Text CreateCenteredPanelText(Transform parent, string name, string text, Vector2 position, float fontSize)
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
        label.fontSizeMin = 24f;
        label.fontSizeMax = fontSize;
        label.outlineColor = Color.black;
        label.outlineWidth = 0.2f;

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

        Image image = buttonObject.GetComponent<Image>();
        image.color = primary ? Color.white : new Color(0.05f, 0.12f, 0.22f, 0.98f);

        TMP_Text label = CreateCenteredPanelText(buttonObject.transform, "Text (TMP)", text, Vector2.zero, 24f);
        RectTransform labelRect = label.rectTransform;
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;
        label.color = primary ? Color.black : Color.white;
        label.outlineWidth = primary ? 0f : 0.15f;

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

    private static System.Type FindMonoBehaviourType(string typeName)
    {
        foreach (System.Type type in TypeCache.GetTypesDerivedFrom<MonoBehaviour>())
        {
            if (type.Name == typeName)
                return type;
        }

        return null;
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
