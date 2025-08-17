using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    [Header("Controls")]
    public KeyCode moveUp = KeyCode.W;
    public KeyCode moveDown = KeyCode.S;

    [Header("Movement")]
    public float speed = 10f;

    private float boundY;
    private Rigidbody2D rb2d;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();

        // Calcula os limites baseado no tamanho da cÃ¢mera e da raquete
        float camHeight = Camera.main.orthographicSize;
        float paddleHalfHeight = transform.localScale.y / 2f;
        boundY = camHeight - paddleHalfHeight;
    }

    void Update()
    {
        HandleMovement();
        ClampPosition();
    }

    void HandleMovement()
    {
        Vector2 vel = rb2d.linearVelocity;

        if (Input.GetKey(moveUp))
        {
            vel.y = speed;
        }
        else if (Input.GetKey(moveDown))
        {
            vel.y = -speed;
        }
        else
        {
            vel.y = 0f;
        }

        rb2d.linearVelocity = vel;
    }

    public void ResetPosition()
    {
        rb2d.linearVelocity = Vector2.zero;

        if (CompareTag("Player1"))
            transform.position = new Vector3(-10f, 0f, 0f); // esquerda
        else if (CompareTag("Player2"))
            transform.position = new Vector3(10f, 0f, 0f);  // direita
    }



    void ClampPosition()
    {
        Vector3 pos = transform.position;
        pos.y = Mathf.Clamp(pos.y, -boundY, boundY);
        transform.position = pos;
    }
}