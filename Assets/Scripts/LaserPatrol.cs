using UnityEngine;

public class LaserPatrol : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float speed = 3f;

    private Transform target;

    void Start()
    {
        target = pointB;
    }

    void Update()
    {
        // Lazer hareket
        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        // Hedef değiştir
        if (Vector3.Distance(transform.position, target.position) < 0.1f)
        {
            target = (target == pointA) ? pointB : pointA;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Oyuncu lazerle temas eder etmez ölür
        if (other.CompareTag("Player"))
        {
            // İstersen animasyon ekleyebilirsin
            other.gameObject.SetActive(false);

            Debug.Log("Player killed by laser light!");
        }
    }
}
