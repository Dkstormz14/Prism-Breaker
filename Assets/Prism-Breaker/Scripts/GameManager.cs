using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public BallMovement ball { get; private set; }
    public Paddle paddle { get; private set; }
    public Bricks[] bricks { get; private set; }
    public GameOverScreen gameOverScreen { get; private set; }

    public int level = 1;
    public int score = 0;
    public int lives = 3;

    private void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
        SceneManager.sceneLoaded += OnLevelLoaded;
    }

    private void Start()
    {
        NewGame();
    }

    public void NewGame()
    {
        this.score = 0;
        this.lives = 3;
        Time.timeScale = 1f;
        LoadLevel(1);
    }

    public void LoadLevel(int level)
    {
        this.level = level;

        if (level > 2)
        {
            SceneManager.LoadScene("WinScreen");
        }
        else
        {
            SceneManager.LoadScene("Level " + level);
        }
    }

    private void OnLevelLoaded(Scene scene, LoadSceneMode mode)
    {
        this.ball = FindFirstObjectByType<BallMovement>();
        this.paddle = FindFirstObjectByType<Paddle>();
        this.bricks = FindObjectsOfType<Bricks>();
        this.gameOverScreen = FindFirstObjectByType<GameOverScreen>(FindObjectsInactive.Include);
    }

    private void ResetLevel()
    {
        this.ball.ResetBall();
        this.paddle.ResetPaddle();

        //for (int i = 0; i < this.bricks.Length; i++)
        //{
       //     this.bricks[i].ResetBricks();
       // }
    }

    private void GameOver()
    {
        if (gameOverScreen != null)
        {
            gameOverScreen.Setup(this.score);
        }
        else
        {
            Debug.LogError("Game Over Screen is missing!");
        }
    }


    public void Miss()
    {
        this.lives--;
        if (this.lives > 0)
        {
            ResetLevel();
            // Game over logic
        }
        else
        {
            GameOver();
        }
    }

    public void Hit(Bricks bricks)
    {
        this.score += bricks.points;

        if (IsLevelCleared())
        {
            LoadLevel(this.level + 1);
        }
    }

    private bool IsLevelCleared()
    {
        for (int i = 0; i < this.bricks.Length; i++)
        {
            if (this.bricks[i].gameObject.activeInHierarchy && !this.bricks[i].unbreakable)
            {
                return false;
            }
        }
        return true;
    }
}
