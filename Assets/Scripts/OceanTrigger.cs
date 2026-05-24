using UnityEngine;

public class OceanTrigger : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            GolfBall ball = other.GetComponent<GolfBall>();
            if (ball != null)
            {
                ball.TeleportToPrevious();
                GameManager.Instance.ShowMessage("Out of bounds! +1 penalty", Color.yellow);
                GameManager.Instance.AddStroke();
            }
        }
    }
}