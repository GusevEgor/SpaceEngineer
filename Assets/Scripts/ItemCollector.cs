using UnityEngine;
using TMPro;

public class ItemCollector : MonoBehaviour
{
    [SerializeField] private int totalParts = 6;
    [SerializeField] private TMP_Text partsText;
    [SerializeField] private GameObject pickupText;

    private EnginePart currentPart;
    private TMP_Text pickupLabel;

    public int CollectedParts { get; private set; }
    public int TotalParts => totalParts;
    public int RemainingParts => Mathf.Max(0, totalParts - CollectedParts);
    public bool HasAllParts => CollectedParts >= totalParts;

    private void Awake()
    {
        if (pickupText != null)
            pickupLabel = pickupText.GetComponent<TMP_Text>();

        ConfigureObjectiveText();
    }

    private void Start()
    {
        HideContextHint();
        UpdateObjective();
    }

    private void Update()
    {
        if (currentPart != null && Input.GetKeyDown(KeyCode.E))
            CollectCurrentPart();
    }

    public bool AddPart(EnginePart part)
    {
        if (part == null || !part.TryCollect())
            return false;

        CollectedParts++;
        currentPart = null;

        HideContextHint();
        UpdateObjective();

        return true;
    }

    public void ShowContextHint(string message)
    {
        if (pickupText == null)
            return;

        if (pickupLabel != null)
            pickupLabel.text = message;

        pickupText.SetActive(true);
    }

    public void HideContextHint()
    {
        if (pickupText != null)
            pickupText.SetActive(false);
    }

    private void CollectCurrentPart()
    {
        AddPart(currentPart);
    }

    private void UpdateObjective()
    {
        if (partsText == null)
            return;

        partsText.text = HasAllParts
            ? "Return to the engine"
            : "Collect engine parts: " + CollectedParts + "/" + totalParts;
    }

    private void ConfigureObjectiveText()
    {
        if (partsText == null)
            return;

        RectTransform rectTransform = partsText.rectTransform;
        rectTransform.anchorMin = new Vector2(0f, 1f);
        rectTransform.anchorMax = new Vector2(0f, 1f);
        rectTransform.pivot = new Vector2(0f, 1f);
        rectTransform.anchoredPosition = new Vector2(24f, -24f);
        rectTransform.sizeDelta = new Vector2(560f, 64f);

        partsText.alignment = TextAlignmentOptions.TopLeft;
        partsText.enableWordWrapping = false;
        partsText.enableAutoSizing = true;
        partsText.fontSizeMin = 18f;
        partsText.fontSizeMax = 32f;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        EnginePart part = other.GetComponent<EnginePart>();

        if (part == null || part.IsCollected)
            return;

        currentPart = part;
        ShowContextHint("[E] Pick up part");
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        EnginePart part = other.GetComponent<EnginePart>();

        if (part == currentPart)
        {
            currentPart = null;
            HideContextHint();
        }
    }
}
