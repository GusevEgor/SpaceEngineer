using TMPro;
using UnityEngine;

public class Level3Controller : MonoBehaviour
{
    [SerializeField] private int requiredValves = 3;
    [SerializeField] private TMP_Text objectiveText;
    [SerializeField] private TMP_Text contextText;
    [SerializeField] private SpriteRenderer reactorRenderer;
    [SerializeField] private SpriteRenderer consoleRenderer;
    [SerializeField] private GameObject completePanel;
    [SerializeField] private WorldTimeController worldTimeController;
    [SerializeField] private string completeMessage = "Reactor stabilized";

    private int openedValves;
    private bool completed;

    public bool IsConsoleUnlocked => openedValves >= requiredValves;

    private void Awake()
    {
        SceneFlowController.ResetGlobalState();

        if (worldTimeController == null)
            worldTimeController = FindFirstObjectByType<WorldTimeController>();

        if (worldTimeController != null)
            worldTimeController.ResetController();

        if (completePanel != null)
            completePanel.SetActive(false);

        UpdateObjective();
        UpdateConsoleVisual();
        HideHint();
    }

    public bool OpenValve(CoolingValve valve)
    {
        if (valve == null || valve.IsOpen || completed)
            return false;

        openedValves++;
        UpdateObjective();
        UpdateConsoleVisual();

        if (IsConsoleUnlocked)
            ShowHint("Reactor console unlocked");

        return true;
    }

    public void ShowConsoleHint()
    {
        ShowHint(IsConsoleUnlocked ? "[E] Stabilize reactor" : "Open all cooling valves");
    }

    public void TryCompleteLevel(PlayerController player)
    {
        if (completed)
            return;

        if (!IsConsoleUnlocked)
        {
            ShowHint("Open all cooling valves");
            return;
        }

        completed = true;
        HideHint();

        if (player != null)
            player.enabled = false;

        Rigidbody2D rb = player != null ? player.GetComponent<Rigidbody2D>() : null;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        if (reactorRenderer != null)
            reactorRenderer.color = new Color(0.25f, 1f, 0.55f, 1f);

        if (completePanel != null)
        {
            completePanel.SetActive(true);
            LevelCompleteUI ui = completePanel.GetComponent<LevelCompleteUI>();

            if (ui == null)
                ui = completePanel.AddComponent<LevelCompleteUI>();

            ui.SetCompleteMessage(completeMessage);
            ui.SetNextSceneName(SceneFlowController.FinalScene);
        }
    }

    public void ShowHint(string message)
    {
        if (contextText == null)
            return;

        contextText.text = message;
        contextText.gameObject.SetActive(true);
    }

    public void HideHint()
    {
        if (contextText != null)
            contextText.gameObject.SetActive(false);
    }

    private void UpdateObjective()
    {
        if (objectiveText != null)
            objectiveText.text = "Cooling valves: " + openedValves + "/" + requiredValves;
    }

    private void UpdateConsoleVisual()
    {
        if (consoleRenderer != null)
            consoleRenderer.color = IsConsoleUnlocked ? new Color(0.25f, 0.85f, 1f, 1f) : new Color(0.45f, 0.45f, 0.5f, 1f);
    }
}
