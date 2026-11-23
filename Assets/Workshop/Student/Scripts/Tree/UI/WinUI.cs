using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class WinUI : MonoBehaviour
{
    public static bool HasWon = false;

    public GameObject winPanel;
    public TextMeshProUGUI winText;

    private void Start()
    {
        HasWon = false;
        Time.timeScale = 1f;
        winPanel.SetActive(false);
    }

    public void ShowWin()
    {
        HasWon = true;

        winPanel.SetActive(true);
        winText.text = "YOU WIN";

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Debug.Log("RESTART CLICKED");

        Time.timeScale = 1f;
        HasWon = false;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }
}