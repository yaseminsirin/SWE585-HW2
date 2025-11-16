using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorTrigger : MonoBehaviour
{
    public KeyPickup keyScript;  
    public GameObject winUI;     

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        Debug.Log("PLAYER DOOR AREA");

        if (keyScript != null && keyScript.IsKeyTaken())
        {
            Debug.Log("WIN! KEY WITH PLAYER");
            winUI.SetActive(true);
            Time.timeScale = 0f; // oyunu durdur
        }
        else
        {
            Debug.Log("NEED KEY TO OPEN DOOR");
        }
    }

    // 🔥 Button’ın görebilmesi için public void ve parametresiz olmalı!
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
