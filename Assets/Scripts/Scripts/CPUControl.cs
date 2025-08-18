using UnityEngine;

public class CPUControl : MonoBehaviour
{
    public float speed = 8f;
    private Rigidbody2D rb2d;
    private Transform ball;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        GameObject ballObj = GameObject.FindGameObjectWithTag("Ball");
        if (ballObj != null)
            ball = ballObj.transform;
    }

    void FixedUpdate()
    {
        if (ball == null) return;

        // Segue a bola somente no eixo Y
        if (ball.position.y > transform.position.y + 0.5f)
        {
            rb2d.linearVelocity = new Vector2(0, speed);
        }
        else if (ball.position.y < transform.position.y - 0.5f)
        {
            rb2d.linearVelocity = new Vector2(0, -speed);
        }
        else
        {
            rb2d.linearVelocity = Vector2.zero;
        }
    }
}
