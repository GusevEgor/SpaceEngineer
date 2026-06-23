using UnityEngine;

public class RespawnZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        CheckpointRespawn respawn = other.GetComponent<CheckpointRespawn>();

        if (respawn != null)
            respawn.Respawn();
    }
}
