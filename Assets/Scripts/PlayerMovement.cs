using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float acceleration = 20f;
    public float jumpForce = 7f;

    public AudioClip jumpSound;   // 🔊 Eklenen 1
    private AudioSource audioSource; // 🔊 Eklenen 2

    private Rigidbody rb;
    private Vector3 inputDirection;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>(); // 🔊 Eklenen 3
    }

    void Update()
    {
        // Ok tuşlarıyla giriş al
        float x = Input.GetAxis("Horizontal");  // ← → 
        float z = Input.GetAxis("Vertical");    // ↑ ↓ 

        // Kameranın yönünü al
        Transform cam = Camera.main.transform;

        Vector3 camForward = cam.forward;
        Vector3 camRight = cam.right;

        // Y eksenini sıfırla
        camForward.y = 0;
        camRight.y = 0;

        camForward.Normalize();
        camRight.Normalize();

        // Kameraya göre yön belirle
        inputDirection = (camForward * z + camRight * x).normalized;

        // Oyuncuyu hareket yönüne döndür
        if (inputDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(inputDirection);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
        }

        // Zıplama
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

            // 🔊 Zıplama sesi
            if (jumpSound != null)
                audioSource.PlayOneShot(jumpSound); // 🔊 Eklenen 4
        }
    }

    void FixedUpdate()
    {
        // Hareketi fizik ile uygula
        Vector3 targetVelocity = inputDirection * moveSpeed;
        Vector3 velocity = rb.velocity;

        Vector3 velocityChange = targetVelocity - new Vector3(velocity.x, 0, velocity.z);

        rb.AddForce(velocityChange * acceleration, ForceMode.Acceleration);
    }

    private void OnCollisionStay(Collision collision)
    {
        isGrounded = true;
    }

    private void OnCollisionExit(Collision collision)
    {
        isGrounded = false;
    }
}
