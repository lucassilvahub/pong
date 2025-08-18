using UnityEngine;
using System.Collections;

public class SideWalls : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D hitInfo)
    {
        if (hitInfo.CompareTag("Ball"))
        {
            string wallName = transform.name;
            GameManager.Score(wallName);

            StartCoroutine(DelayedRestart(hitInfo.GetComponent<BallControl>()));
        }
    }

    private IEnumerator DelayedRestart(BallControl ball)
    {
        yield return new WaitForSeconds(0.5f);

        if (ball != null)
            ball.RestartGame();
    }
}
