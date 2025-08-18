using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BallControl : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float initialSpeed = 10f;
    [SerializeField] private float launchDelay = 2f;

    private Rigidbody2D rb2d;
    private bool isLaunched = false;

    // Lista estática de todas as bolas na cena
    private static List<BallControl> allBalls = new List<BallControl>();

    void Awake()
    {
        rb2d = GetComponent<Rigidbody2D>();
        if (!allBalls.Contains(this))
            allBalls.Add(this);
    }

    void Start()
    {
        ResetBall();
        StartCoroutine(LaunchAfterDelay(launchDelay));
    }

    private IEnumerator LaunchAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (isLaunched || rb2d.linearVelocity.magnitude > 0.1f)
            yield break;

        Vector2 direction = GetInitialDirection();
        rb2d.linearVelocity = direction * initialSpeed;
        isLaunched = true;
    }

    private Vector2 GetInitialDirection()
    {
        // Direção baseada no nome da bola
        if (gameObject.name == "Ball")
            return new Vector2(1f, Random.Range(-0.5f, 0.5f)).normalized;
        else if (gameObject.name == "Ball2")
            return new Vector2(-1f, Random.Range(-0.5f, 0.5f)).normalized;
        else
            return (Random.value < 0.5f)
                ? new Vector2(1f, Random.Range(-0.5f, 0.5f)).normalized
                : new Vector2(-1f, Random.Range(-0.5f, 0.5f)).normalized;
    }

    void Update()
    {
        // Mantém velocidade constante
        if (isLaunched && rb2d.linearVelocity.magnitude > 0.01f)
        {
            rb2d.linearVelocity = rb2d.linearVelocity.normalized * initialSpeed;
        }
    }

    void OnCollisionEnter2D(Collision2D coll)
    {
        if (coll.collider.CompareTag("Player"))
        {
            float hitFactor = (transform.position.y - coll.transform.position.y) / coll.collider.bounds.size.y;
            Vector2 direction = (coll.transform.position.x < 0)
                ? new Vector2(1f, hitFactor).normalized
                : new Vector2(-1f, hitFactor).normalized;

            rb2d.linearVelocity = direction * initialSpeed;
            isLaunched = true;
        }
    }

    public void ResetBall()
    {
        rb2d.linearVelocity = Vector2.zero;
        transform.position = Vector2.zero;
        isLaunched = false;
    }

    public void RestartGame(float delay = 1f)
    {
        ResetBall();
        StartCoroutine(LaunchAfterDelay(delay));
    }

    // Função para reiniciar todas as bolas simultaneamente
    public static void RestartAllBalls(float delay = 1f)
    {
        foreach (var ball in allBalls)
        {
            if (ball != null)
                ball.RestartGame(delay);
        }
    }
}
