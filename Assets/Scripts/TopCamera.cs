using UnityEngine;

public class TopCamera : MonoBehaviour
{
    public Transform ball;
    public float height      = 25f;
    public float smoothSpeed = 5f;

    void LateUpdate()
    {
        if (ball == null) return;
        Vector3 target = new Vector3(ball.position.x, height, ball.position.z);
        transform.position = Vector3.Lerp(transform.position, target, Time.deltaTime * smoothSpeed);
        transform.rotation = Quaternion.Euler(90f, 0f, 0f);
    }
}