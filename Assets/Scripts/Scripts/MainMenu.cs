using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayPvP()
    {
        PlayerPrefs.SetInt("GameMode", 0); // 0 = PvP
        SceneManager.LoadScene("Game");
    }

    public void PlayPvCPU()
    {
        PlayerPrefs.SetInt("GameMode", 1); // 1 = PvCPU
        SceneManager.LoadScene("Game");
    }

    public void QuitGame()
    {
        Debug.Log("Saindo do jogo...");
        Application.Quit();
    }
}
