using UnityEngine;

public class BallControl : MonoBehaviour
{
    [SerializeField] private float initialSpeed = 10f;
    private Rigidbody2D rb2d;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        Invoke("GoBall", 2f);
    }

    void GoBall()
    {
        ResetBall();

        Vector2 direction;

        if (gameObject.name == "Ball") // primeira bola vai para direita
        {
            direction = new Vector2(1f, Random.Range(-0.5f, 0.5f)).normalized;
        }
        else if (gameObject.name == "Ball2") // segunda bola vai para esquerda
        {
            direction = new Vector2(-1f, Random.Range(-0.5f, 0.5f)).normalized;
        }
        else // fallback: comportamento antigo
        {
            float rand = Random.Range(0f, 2f);
            direction = (rand < 1f)
                ? new Vector2(1f, Random.Range(-0.5f, 0.5f)).normalized
                : new Vector2(-1f, Random.Range(-0.5f, 0.5f)).normalized;
        }

        rb2d.linearVelocity = direction * initialSpeed;
    }


    void OnCollisionEnter2D(Collision2D coll)
    {
        if (coll.collider.CompareTag("Player"))
        {
            // Calcula o ponto de impacto na raquete (-1 = topo, 1 = base)
            float hitFactor = (transform.position.y - coll.transform.position.y) / coll.collider.bounds.size.y;

            // Determina a direÃ§Ã£o baseada em qual lado da tela estÃ¡ a raquete
            Vector2 direction;
            if (coll.transform.position.x < 0) // Raquete esquerda
            {
                direction = new Vector2(1f, hitFactor).normalized;
            }
            else // Raquete direita
            {
                direction = new Vector2(-1f, hitFactor).normalized;
            }

            // Aplica a nova velocidade
            rb2d.linearVelocity = direction * initialSpeed;
        }
    }

    void ResetBall()
    {
        rb2d.linearVelocity = Vector2.zero;
        transform.position = Vector2.zero;
    }

    void RestartGame()
    {
        ResetBall();
        Invoke("GoBall", 1f);
    }

    void Update()
    {
        // MantÃ©m velocidade constante
        if (rb2d.linearVelocity.magnitude != 0)
        {
            rb2d.linearVelocity = rb2d.linearVelocity.normalized * initialSpeed;
        }
    }
}