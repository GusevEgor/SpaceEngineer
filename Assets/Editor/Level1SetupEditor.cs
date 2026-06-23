using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Level1SetupEditor
{
    private const string Level1Path = "Assets/Level1.unity";
    private const string GroundLayerName = "Ground";
    private const string PlayerLayerName = "Player";
    private const string GroundCheckName = "GroundCheck";

    [MenuItem("Space Engineer/Setup Level1 Player Physics")]
    public static void SetupLevel1PlayerPhysics()
    {
        Scene scene = EditorSceneManager.OpenScene(Level1Path, OpenSceneMode.Single);

        int groundLayer = EnsureLayer(GroundLayerName);
        int playerLayer = LayerMask.NameToLayer(PlayerLayerName);

        if (groundLayer < 0)
            throw new System.InvalidOperationException("Ground layer could not be created.");

        PlayerController player = Object.FindFirstObjectByType<PlayerController>();

        if (player == null)
            throw new System.InvalidOperationException("PlayerController was not found in Level1.");

        GameObject playerObject = player.gameObject;

        if (playerLayer >= 0)
            playerObject.layer = playerLayer;

        Rigidbody2D rb = playerObject.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = 1f;
            rb.freezeRotation = true;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }

        BoxCollider2D playerCollider = playerObject.GetComponent<BoxCollider2D>();

        if (playerCollider != null)
            playerCollider.isTrigger = false;

        Transform groundCheck = playerObject.transform.Find(GroundCheckName);

        if (groundCheck == null)
        {
            GameObject groundCheckObject = new GameObject(GroundCheckName);
            groundCheck = groundCheckObject.transform;
            groundCheck.SetParent(playerObject.transform);
        }

        groundCheck.localPosition = new Vector3(0f, -0.56f, 0f);
        groundCheck.localRotation = Quaternion.identity;
        groundCheck.localScale = Vector3.one;

        SerializedObject serializedPlayer = new SerializedObject(player);
        serializedPlayer.FindProperty("groundCheck").objectReferenceValue = groundCheck;
        serializedPlayer.FindProperty("groundCheckRadius").floatValue = 0.18f;
        serializedPlayer.FindProperty("groundLayer").intValue = 1 << groundLayer;
        serializedPlayer.FindProperty("coyoteTime").floatValue = 0.08f;
        serializedPlayer.FindProperty("jumpBufferTime").floatValue = 0.08f;
        serializedPlayer.ApplyModifiedPropertiesWithoutUndo();

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
            {
                GameObject obj = child.gameObject;

                if (obj == playerObject || obj.GetComponent<EnginePart>() != null)
                    continue;

                if (!LooksLikeGround(obj))
                    continue;

                obj.layer = groundLayer;

                Collider2D collider = obj.GetComponent<Collider2D>();

                if (collider != null)
                    collider.isTrigger = false;
            }
        }

        CameraController cameraController = Object.FindFirstObjectByType<CameraController>();

        if (cameraController != null)
        {
            SerializedObject serializedCamera = new SerializedObject(cameraController);
            serializedCamera.FindProperty("player").objectReferenceValue = playerObject.transform;
            serializedCamera.FindProperty("followSmoothTime").floatValue = 0.15f;
            serializedCamera.ApplyModifiedPropertiesWithoutUndo();
        }

        Physics2D.gravity = Vector2.down * 9.81f;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        Debug.Log("Level1 player physics setup completed.");
    }

    private static bool LooksLikeGround(GameObject obj)
    {
        if (obj.GetComponent<Collider2D>() == null)
            return false;

        string name = obj.name.ToLowerInvariant();
        return name.Contains("asteroid") || name == "start" || name == "square";
    }

    private static int EnsureLayer(string layerName)
    {
        int existingLayer = LayerMask.NameToLayer(layerName);

        if (existingLayer >= 0)
            return existingLayer;

        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset").First());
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

        return -1;
    }
}
