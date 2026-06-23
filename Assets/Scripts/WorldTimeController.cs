using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WorldTimeController : MonoBehaviour
{
    [SerializeField] private float normalScale = 1f;
    [SerializeField] private float slowedScale = 0.3f;
    [SerializeField] private float maxEnergy = 4f;
    [SerializeField] private float drainPerSecond = 1f;
    [SerializeField] private float recoverPerSecond = 0.65f;
    [SerializeField] private Image energyFill;
    [SerializeField] private TMP_Text energyText;

    private float energy;

    public static WorldTimeController Instance { get; private set; }
    public static float WorldScale => Instance != null ? Instance.CurrentScale : 1f;

    public float CurrentScale { get; private set; } = 1f;
    public float Energy01 => maxEnergy > 0f ? Mathf.Clamp01(energy / maxEnergy) : 0f;
    public bool IsSlowing { get; private set; }

    private void Awake()
    {
        Instance = this;
        ResetController();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void Update()
    {
        bool wantsSlow = Input.GetKey(KeyCode.LeftShift) && energy > 0f && Time.timeScale > 0f;
        IsSlowing = wantsSlow;
        CurrentScale = wantsSlow ? slowedScale : normalScale;

        if (wantsSlow)
            energy = Mathf.Max(0f, energy - drainPerSecond * Time.unscaledDeltaTime);
        else
            energy = Mathf.Min(maxEnergy, energy + recoverPerSecond * Time.unscaledDeltaTime);

        if (energy <= 0f)
        {
            IsSlowing = false;
            CurrentScale = normalScale;
        }

        UpdateUi();
    }

    public void ResetController()
    {
        energy = maxEnergy;
        CurrentScale = normalScale;
        IsSlowing = false;
        UpdateUi();
    }

    private void UpdateUi()
    {
        if (energyFill != null)
            energyFill.fillAmount = Energy01;

        if (energyText != null)
            energyText.text = "Slow energy: " + Mathf.RoundToInt(Energy01 * 100f) + "%";
    }
}
