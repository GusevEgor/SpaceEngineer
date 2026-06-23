using UnityEngine;

public class PistonHazard : MonoBehaviour
{
    [SerializeField] private Transform impactHead;
    [SerializeField] private Transform rod;
    [SerializeField] private Vector3 extendedOffset = new Vector3(1.8f, 0f, 0f);
    [SerializeField] private float speed = 5f;

    private Vector3 headStart;
    private Vector3 rodStartScale;
    private float localTime;

    private void Awake()
    {
        if (impactHead == null)
            impactHead = transform;

        headStart = impactHead.localPosition;

        if (rod != null)
            rodStartScale = rod.localScale;
    }

    private void Update()
    {
        localTime += Time.deltaTime * WorldTimeController.WorldScale;
        float phase = Mathf.PingPong(localTime * speed, 1f);
        impactHead.localPosition = headStart + extendedOffset * phase;

        if (rod != null)
            rod.localScale = new Vector3(Mathf.Max(0.1f, rodStartScale.x + Mathf.Abs(extendedOffset.x) * phase), rodStartScale.y, rodStartScale.z);
    }
}
