using UnityEngine;

public class Rotator : MonoBehaviour
{
    public float speed = 50f;  // saniyede kaç derece döneceği

    void Update()
    {
        // Y ekseni etrafında sürekli dönsün
        transform.Rotate(0, speed * Time.deltaTime, 0);
    }
}
