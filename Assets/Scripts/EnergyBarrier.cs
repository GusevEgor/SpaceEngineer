using UnityEngine;

public class EnergyBarrier : MonoBehaviour
{
    [SerializeField] private GameObject beam;
    [SerializeField] private Collider2D hazardCollider;
    [SerializeField] private float onDuration = 0.8f;
    [SerializeField] private float offDuration = 0.55f;

    private float timer;
    private bool active = true;

    private void Awake()
    {
        ApplyState();
    }

    private void Update()
    {
        float duration = active ? onDuration : offDuration;
        timer += Time.deltaTime * WorldTimeController.WorldScale;

        if (timer < duration)
            return;

        timer = 0f;
        active = !active;
        ApplyState();
    }

    private void ApplyState()
    {
        if (beam != null)
            beam.SetActive(active);

        if (hazardCollider != null)
            hazardCollider.enabled = active;
    }
}
