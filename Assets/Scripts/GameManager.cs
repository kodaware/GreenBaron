using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public Text scoreText;
    public GameObject playButton;
    public GameObject gameOver;
    public Player player;

    private int score;

    private void Awake()
    {
        Application.targetFrameRate = 60; // sets the frame rate to 60
        Pause();
    }

    public void Play()
    {
        score = 0;
        scoreText.text = score.ToString();
        gameOver.SetActive(false);
        playButton.SetActive(false);
        Time.timeScale = 1f;    // unfreezes the game
        player.enabled = true;  // reenable the player

        // destroy all pipes
        Pipes[] pipes = FindObjectsOfType<Pipes>();
        for(int i = 0; i < pipes.Length; i++)
        {
            Destroy(pipes[i].gameObject);
        }
    }

    public void Pause()
    {
        Time.timeScale = 0;     // freezes the game
        player.enabled = false; // disables the player
    }

    public void IncreaseScore() 
    { 
        score++;
        scoreText.text = score.ToString();
    }

    public void GameOver() 
    {
        gameOver.SetActive(true);
        playButton.SetActive(true);
        Pause();
    }
}
