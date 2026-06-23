using UnityEngine;

public class FinishZone : MonoBehaviour
{
    [SerializeField] private GameObject winPanel;
    [SerializeField] private string repairedMessage = "Engine repaired";

    private ItemCollector currentCollector;
    private bool completed;

    private void Start()
    {
        if (winPanel != null)
            winPanel.SetActive(false);
    }

    private void Update()
    {
        if (completed || currentCollector == null)
            return;

        if (Input.GetKeyDown(KeyCode.E) && currentCollector.HasAllParts)
            CompleteLevel();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (completed)
            return;

        ItemCollector collector = other.GetComponent<ItemCollector>();

        if (collector == null)
            return;

        currentCollector = collector;
        UpdateHint();
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (completed)
            return;

        if (currentCollector != null)
            UpdateHint();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (completed)
            return;

        ItemCollector collector = other.GetComponent<ItemCollector>();

        if (collector == null || collector != currentCollector)
            return;

        currentCollector.HideContextHint();
        currentCollector = null;
    }

    private void UpdateHint()
    {
        if (completed)
            return;

        if (currentCollector == null)
            return;

        if (currentCollector.HasAllParts)
        {
            currentCollector.ShowContextHint("[E] Repair engine");
            return;
        }

        string suffix = currentCollector.RemainingParts == 1 ? " part" : " parts";
        currentCollector.ShowContextHint("Need " + currentCollector.RemainingParts + suffix);
    }

    private void CompleteLevel()
    {
        completed = true;

        if (currentCollector != null)
            currentCollector.HideContextHint();

        PlayerController player = currentCollector != null
            ? currentCollector.GetComponent<PlayerController>()
            : null;

        if (player != null)
            player.enabled = false;

        Rigidbody2D rb = currentCollector != null
            ? currentCollector.GetComponent<Rigidbody2D>()
            : null;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        if (winPanel != null)
        {
            winPanel.SetActive(true);
            LevelCompleteUI levelCompleteUI = winPanel.GetComponent<LevelCompleteUI>();

            if (levelCompleteUI == null)
                levelCompleteUI = winPanel.AddComponent<LevelCompleteUI>();

            if (levelCompleteUI != null)
            {
                levelCompleteUI.SetNextSceneName(SceneFlowController.Level2Scene);
                levelCompleteUI.SetCompleteMessage(repairedMessage);
            }
        }

        currentCollector = null;
    }
}
