using UnityEngine;

public class KillZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Rigidbody sıfırlansın
            Rigidbody rb = other.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.velocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            // Player'ı respawn noktasına ışınla
            Transform respawnPoint = GameObject.FindGameObjectWithTag("Respawn").transform;
            other.transform.position = respawnPoint.position + Vector3.up * 1.2f;
        }
    }
}
