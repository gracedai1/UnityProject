
using UnityEngine;

public class GameControls : MonoBehaviour
{
    public static GameControls Instance { get; private set; }

    public bool gameStarted = false;
    public bool gamePaused = false;
    public bool gameOver = false;

    void Awake()
    {
        // makes sure there only 1 instance
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void StartGame()
    {
        // starts game!
        gameStarted = true;
        gamePaused = false;
        gameOver = false;
    }

    public void PauseGame()
    {
        // pauses / resumes game
        gamePaused = !gamePaused;
    }

    public void EndGame()
    {
        gameOver = true; //ends game
    }
}
