using UnityEngine;

public class DamageZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        CheckpointRespawn respawn = other.GetComponent<CheckpointRespawn>();

        if (respawn != null)
            respawn.Respawn();
    }
}
