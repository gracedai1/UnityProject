
using UnityEngine;

public class FinalGameControls : MonoBehaviour
{
    public static FinalGameControls Instance { get; private set; }

    public bool gameStarted = false;
    public bool gamePaused = false;
    public bool gameOver = false;

    void Awake()
    {
        // makes sure theres only 1 instance
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void StartGame()
    {
        // starts a new sesh
        gameStarted = true;
        gamePaused = false;
        gameOver = false;
    }

    public void PauseGame()
    {
        // pauses or resumes the game
        gamePaused = !gamePaused;
    }

    public void EndGame()
    {
        gameOver = true; //ends game
    }
}
