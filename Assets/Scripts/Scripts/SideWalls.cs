using UnityEngine;
using System.Collections;

public class SideWalls : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D hitInfo)
    {
        // Verifica se Ã© a bola pela tag
        if (hitInfo.CompareTag("Ball"))
        {
            string wallName = transform.name;
            GameManager.Score(wallName);

            // Pequeno delay antes de reiniciar para dar feedback visual
            StartCoroutine(DelayedRestart(hitInfo.gameObject));
        }
    }

    private IEnumerator DelayedRestart(GameObject ball)
    {
        yield return new WaitForSeconds(0.5f);

        if (ball != null)
        {
            ball.SendMessage("RestartGame", null, SendMessageOptions.RequireReceiver);
        }
    }
}