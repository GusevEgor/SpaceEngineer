using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishZone : MonoBehaviour
{
    [SerializeField] private int requiredParts = 6;
    [SerializeField] private GameObject winPanel;

    private void OnTriggerEnter2D(Collider2D other)
    {
        ItemCollector collector =
            other.GetComponent<ItemCollector>();

        if (collector == null)
            return;

        if (collector.collectedParts >= requiredParts)
        {
            winPanel.SetActive(true);

            Time.timeScale = 0f;
        }
    }
}