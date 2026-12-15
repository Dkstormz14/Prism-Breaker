using UnityEngine;
using TMPro;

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
        FindFirstObjectByType<GameManager>().NewGame();
    }
}
