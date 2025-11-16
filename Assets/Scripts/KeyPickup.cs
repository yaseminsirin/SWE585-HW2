using UnityEngine;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Rigidbody))]
public class KeyPickup : MonoBehaviour
{
    public bool isCollected = false;

    private Transform player;
    private Vector3 startPos;
    private Quaternion startRot;

    private Rigidbody rb;
    private Collider col;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();

        rb.isKinematic = true;
        col.isTrigger = true;
    }

    void Start()
    {
        startPos = transform.position;
        startRot = transform.rotation;
    }

    void Update()
    {
        if (isCollected && player != null)
        {
            Vector3 attachPos = player.position 
                                + player.up * 1.3f
                                - player.forward * 0.3f;

            transform.position = attachPos;
            transform.rotation = player.rotation;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (isCollected) return;

        if (other.CompareTag("Player") && Input.GetKeyDown(KeyCode.E))
        {
            isCollected = true;
            player = other.transform;

            rb.isKinematic = true;
            col.enabled = false;

            Debug.Log("KEY PICKED UP & ATTACHED");
        }
    }

    public void ResetKey()
    {
        isCollected = false;
        player = null;

        col.enabled = true;
        rb.isKinematic = true;

        transform.position = startPos;
        transform.rotation = startRot;

        Debug.Log("KEY RESET");
    }

    // 🔥 ASIL DOĞRU METHOD
    public bool IsKeyTaken()
    {
        return isCollected;
    }
}
