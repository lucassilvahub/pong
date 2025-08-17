using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Game Settings")]
    public int maxScore = 10;
    public GUISkin layout;

    [Header("Score")]
    public static int PlayerScore1 = 0;
    public static int PlayerScore2 = 0;

    private GameObject theBall;
    private bool gameEnded = false;

    void Start()
    {
        // Busca a bola pela tag
        theBall = GameObject.FindGameObjectWithTag("Ball");

        if (theBall == null)
        {
            Debug.LogError("Ball object not found! Make sure your ball GameObject has the 'Ball' tag.");
        }
    }

    public static void Score(string wallID)
    {
        if (wallID == "Leste")
        {
            PlayerScore1++;
        }
        else if (wallID == "Oeste")
        {
            PlayerScore2++;
        }
    }

    void OnGUI()
    {
        if (layout != null)
        {
            GUI.skin = layout;
        }

        // Exibe os placares
        GUI.Label(new Rect(Screen.width / 2 - 150 - 12, 20, 100, 100), PlayerScore1.ToString());
        GUI.Label(new Rect(Screen.width / 2 + 150 + 12, 20, 100, 100), PlayerScore2.ToString());

        // BotÃ£o de restart
        if (GUI.Button(new Rect(Screen.width / 2 - 60, 35, 120, 53), "RESTART"))
        {
            RestartGame();
        }

        // Verifica condiÃ§Ãµes de vitÃ³ria
        if (PlayerScore1 >= maxScore)
        {
            GUI.Label(new Rect(Screen.width / 2 - 150, 200, 300, 100), "PLAYER ONE WINS");
            if (!gameEnded)
            {
                gameEnded = true;
                if (theBall != null)
                {
                    theBall.SendMessage("ResetBall", null, SendMessageOptions.RequireReceiver);
                }
            }
        }
        else if (PlayerScore2 >= maxScore)
        {
            GUI.Label(new Rect(Screen.width / 2 - 150, 200, 300, 100), "PLAYER TWO WINS");
            if (!gameEnded)
            {
                gameEnded = true;
                if (theBall != null)
                {
                    theBall.SendMessage("ResetBall", null, SendMessageOptions.RequireReceiver);
                }
            }
        }
    }

    void RestartGame()
    {
        PlayerScore1 = 0;
        PlayerScore2 = 0;
        gameEnded = false;

        // Reseta TODAS as bolas
        GameObject[] balls = GameObject.FindGameObjectsWithTag("Ball");
        foreach (GameObject ball in balls)
        {
            ball.SendMessage("RestartGame", null, SendMessageOptions.RequireReceiver);
        }

        // Reseta players
        GameObject player1 = GameObject.FindGameObjectWithTag("Player1");
        GameObject player2 = GameObject.FindGameObjectWithTag("Player2");

        if (player1 != null) player1.GetComponent<PlayerControl>().ResetPosition();
        if (player2 != null) player2.GetComponent<PlayerControl>().ResetPosition();
    }

}