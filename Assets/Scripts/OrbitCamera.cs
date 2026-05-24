using UnityEngine;
using UnityEngine.InputSystem;

public class OrbitCamera : MonoBehaviour
{
    public Transform target;
    public float distance    = 12f;
    public float sensitivity = 3f;
    public float minPitch    = 15f, maxPitch = 75f;
    public float smoothSpeed = 8f;

    private float _yaw, _pitch = 45f;

    void LateUpdate()
    {
        if (Mouse.current.rightButton.isPressed)
        {
            Vector2 delta = Mouse.current.delta.ReadValue();
            _yaw   += delta.x * sensitivity * Time.deltaTime * 10f;
            _pitch -= delta.y * sensitivity * Time.deltaTime * 10f;
            _pitch  = Mathf.Clamp(_pitch, minPitch, maxPitch);
        }

        float scroll = Mouse.current.scroll.ReadValue().y;
        distance -= scroll * 0.01f;
        distance  = Mathf.Clamp(distance, 4f, 28f);

        Quaternion rot  = Quaternion.Euler(_pitch, _yaw, 0f);
        Vector3    dest = target.position + rot * new Vector3(0, 0, -distance);

        transform.position = Vector3.Lerp(transform.position, dest, Time.deltaTime * smoothSpeed);
        transform.LookAt(target.position + Vector3.up * 0.5f);
    }
}