using UnityEngine;
using TMPro;

public class ItemCollector : MonoBehaviour
{
    public int collectedParts = 0;

    [SerializeField] private int totalParts = 6;
    [SerializeField] private TMP_Text partsText;
    [SerializeField] private GameObject pickupText;

    private EnginePart currentPart;

    private void Start()
    {
        UpdateUI();
    }

    private void Update()
    {
        if (currentPart != null && Input.GetKeyDown(KeyCode.E))
        {
            collectedParts++;

            Destroy(currentPart.gameObject);

            UpdateUI();

            Debug.Log("Собрано деталей: " + collectedParts);

            currentPart = null;
        }
    }

    private void UpdateUI()
    {
        partsText.text = "Engine Parts: " + collectedParts + "/" + totalParts;
    }

    private void OnTriggerEnter2D(Collider2D other) {
        EnginePart part = other.GetComponent<EnginePart>();

        if (part != null)
        {
            currentPart = part;

            if (pickupText != null)
                pickupText.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other) {
        Debug.Log("Вошёл в FinishZone");
        EnginePart part = other.GetComponent<EnginePart>();

        if (part == currentPart)
        {
            currentPart = null;

            if (pickupText != null)
                pickupText.SetActive(false);
        }
    }
}