using UnityEngine;

public class EnginePart : MonoBehaviour
{
    public bool IsCollected { get; private set; }

    public bool TryCollect()
    {
        if (IsCollected)
            return false;

        IsCollected = true;
        gameObject.SetActive(false);
        Destroy(gameObject);

        return true;
    }
}
