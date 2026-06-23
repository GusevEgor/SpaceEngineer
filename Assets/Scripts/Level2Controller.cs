using TMPro;
using UnityEngine;

public class Level2Controller : MonoBehaviour
{
    [SerializeField] private int requiredStabilizers = 3;
    [SerializeField] private TMP_Text objectiveText;
    [SerializeField] private TMP_Text contextText;
    [SerializeField] private GameObject exitDoor;
    [SerializeField] private Collider2D exitDoorCollider;
    [SerializeField] private GameObject completePanel;
    [SerializeField] private string completeMessage = "Artificial gravity restored";

    private int activatedStabilizers;
    private bool completed;

    public bool IsExitUnlocked => activatedStabilizers >= requiredStabilizers;

    private void Awake()
    {
        SceneFlowController.ResetGlobalState();

        if (completePanel != null)
            completePanel.SetActive(false);

        SetExitOpen(false);
        HideHint();
        UpdateObjective();
    }

    public bool ActivateStabilizer(GravityStabilizer stabilizer)
    {
        if (stabilizer == null || stabilizer.IsActivated || completed)
            return false;

        activatedStabilizers++;
        UpdateObjective();

        if (IsExitUnlocked)
        {
            SetExitOpen(true);
            ShowHint("Exit unlocked");
        }

        return true;
    }

    public void TryCompleteLevel(PlayerController player)
    {
        if (completed)
            return;

        if (!IsExitUnlocked)
        {
            ShowHint("Restore all stabilizers");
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

        if (completePanel != null)
        {
            completePanel.SetActive(true);
            LevelCompleteUI ui = completePanel.GetComponent<LevelCompleteUI>();

            if (ui == null)
                ui = completePanel.AddComponent<LevelCompleteUI>();

            ui.SetCompleteMessage(completeMessage);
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
            objectiveText.text = "Gravity stabilizers: " + activatedStabilizers + "/" + requiredStabilizers;
    }

    private void SetExitOpen(bool open)
    {
        if (exitDoor != null)
            exitDoor.SetActive(!open);

        if (exitDoorCollider != null)
            exitDoorCollider.enabled = !open;
    }
}
