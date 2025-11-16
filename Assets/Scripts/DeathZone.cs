using System.Collections;
using UnityEngine;

public class DeathZone : MonoBehaviour
{
    [SerializeField] private Transform respawnPoint;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        Debug.Log("DEATH ZONE HIT by " + other.name);

        if (respawnPoint == null)
        {
            Debug.LogError("DeathZone: respawnPoint atanmamış!", this);
            return;
        }

        // Oyun hızını garanti altına al
        Time.timeScale = 1f;

        // Respawn işlemini coroutine ile yap (fizik çakışma bug'ını çözer)
        StartCoroutine(RespawnPlayer(other));
    }

    private IEnumerator RespawnPlayer(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody;

        // Rigidbody'yi kısa süreliğine dondur
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        // 1 frame bekle (fizik sistemi resetlensin)
        yield return null;

        // Player'ı respawn noktasına çok az yukarıda ışınla
        other.transform.position = respawnPoint.position + Vector3.up * 0.1f;

        // Rigidbody'yi geri aç
        if (rb != null)
        {
            rb.isKinematic = false;
        }

        // Key resetle
        KeyPickup key = FindObjectOfType<KeyPickup>();
        if (key != null)
        {
            key.ResetKey();
            Debug.Log("KEY RESET");
        }

        Debug.Log("PLAYER RESPAWN at " + (respawnPoint.position + Vector3.up * 0.1f));
    }
}
