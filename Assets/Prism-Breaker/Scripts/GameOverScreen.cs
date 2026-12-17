using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverScreen : MonoBehaviour
{
    public TMP_Text pointsText;

    public void Setup(int score)
    {
        gameObject.SetActive(true);
        pointsText.text = score.ToString() + " Score:  Points";
        Time.timeScale = 0f;
    }

    public void RestartButton()
    {
        Time.timeScale = 1f;

        GameManager gameManager = FindFirstObjectByType<GameManager>();

        gameManager.score = 0;
        gameManager.lives = 3;

        gameManager.LoadLevel(1);
    }

    public void QuitButton()
    {
        Application.Quit();
    }
}

