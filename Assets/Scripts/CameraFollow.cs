using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;       // Player
    public float distance = 5f;    // Arkadaki offset
    public float height = 3.5f;    // Yükseklik offset
    public float smoothSpeed = 10f;
    public float rotateSpeed = 80f;

    private float currentAngle = 0f;

    void LateUpdate()
    {
        if (target == null) return;

        HandleCameraRotation();
        FollowTarget();
    }

    void HandleCameraRotation()
    {
        if (Input.GetKey(KeyCode.X))
            currentAngle += rotateSpeed * Time.deltaTime;

        if (Input.GetKey(KeyCode.Z))
            currentAngle -= rotateSpeed * Time.deltaTime;
    }

    void FollowTarget()
    {
        Quaternion rotation = Quaternion.Euler(0, currentAngle, 0);
        Vector3 offset = rotation * new Vector3(0, height, -distance);

        Vector3 targetPos = target.position + offset;

        // Kamerayı yumuşakça takip et
        transform.position = Vector3.Lerp(transform.position, targetPos, smoothSpeed * Time.deltaTime);

        // Player'a bak
        transform.LookAt(target.position + Vector3.up * 1f);
    }
}
