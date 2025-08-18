using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Game Settings")]
    public int maxScore = 10;
    public GUISkin layout;

    [Header("Score")]
    public static int PlayerScore1 = 0;
    public static int PlayerScore2 = 0;

    private bool gameEnded = false;
    private int gameMode; // 0 = PvP, 1 = PvCPU

    void Awake()
    {
        // Lê o modo de jogo selecionado no menu
        gameMode = PlayerPrefs.GetInt("GameMode", 0);
    }

    void Start()
    {
        // Ativar CPU se for PvCPU
        if (gameMode == 1)
        {
            GameObject player2 = GameObject.FindGameObjectWithTag("Player2");
            if (player2 != null)
            {
                var cpu = player2.AddComponent<CPUControl>();
                cpu.speed = player2.GetComponent<PlayerControl>().speed;
                Destroy(player2.GetComponent<PlayerControl>());
            }
        }

        Time.timeScale = 1f;
    }

    public static void Score(string wallID)
    {
        if (wallID == "Leste")
            PlayerScore1++;
        else if (wallID == "Oeste")
            PlayerScore2++;
    }

    void OnGUI()
    {
        if (layout != null)
            GUI.skin = layout;

        // Exibe placar
        GUI.Label(new Rect(Screen.width / 2 - 150 - 12, 20, 100, 100), PlayerScore1.ToString());
        GUI.Label(new Rect(Screen.width / 2 + 150 + 12, 20, 100, 100), PlayerScore2.ToString());

        // Botão de restart
        if (GUI.Button(new Rect(Screen.width / 2 - 60, 35, 120, 53), "RESTART"))
        {
            RestartGame();
        }

        // Botão para voltar ao menu
        if (GUI.Button(new Rect(Screen.width / 2 - 60, 100, 120, 53), "MENU"))
        {
            BackToMainMenu();
        }

        // Checa condição de vitória
        if (PlayerScore1 >= maxScore)
        {
            GUI.Label(new Rect(Screen.width / 2 - 150, 200, 300, 100), "PLAYER ONE WINS");
            EndGame();
        }
        else if (PlayerScore2 >= maxScore)
        {
            GUI.Label(new Rect(Screen.width / 2 - 150, 200, 300, 100), "PLAYER TWO WINS");
            EndGame();
        }
    }

    // Função para voltar ao menu principal
    private void BackToMainMenu()
    {
        Time.timeScale = 1f; // garante que o jogo não esteja pausado
        SceneManager.LoadScene("Menu");

        // Resetar o placar
        PlayerScore1 = 0;
        PlayerScore2 = 0;
    }

    void EndGame()
    {
        if (!gameEnded)
        {
            gameEnded = true;
            Time.timeScale = 0f;
            BallControl.RestartAllBalls(0f); // Reset imediato da bola
        }
    }

    void RestartGame()
    {
        PlayerScore1 = 0;
        PlayerScore2 = 0;
        gameEnded = false;

        // Unfreeze do jogo
        Time.timeScale = 1f;

        // Reinicia todas as bolas com delay
        BallControl.RestartAllBalls(1f);

        // Reset players
        ResetPlayers();
    }

    private void ResetPlayers()
    {
        GameObject player1 = GameObject.FindGameObjectWithTag("Player1");
        GameObject player2 = GameObject.FindGameObjectWithTag("Player2");

        if (player1 != null && player1.GetComponent<PlayerControl>() != null)
            player1.GetComponent<PlayerControl>().ResetPosition();

        if (player2 != null && player2.GetComponent<PlayerControl>() != null)
            player2.GetComponent<PlayerControl>().ResetPosition();
    }
}
