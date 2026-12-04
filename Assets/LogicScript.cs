using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class LogicScript : MonoBehaviour
{

    public int playerScore;
    public TextMeshProUGUI scoreText;
    public GameObject gameWonScreen;
    public PlayerMovement rat;
    public AudioSource audioMenu;
    public AudioSource audioGame;
    public AudioSource audioWin;

    public AudioSource audioSelect;

    void Start()
    {
        rat = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>();
        audioGame.Play();
    }

    // Increase player score and check for win condition
    [ContextMenu("Incease Score")]
    public void addScore(int scoreToAdd)
    {
        playerScore = playerScore + scoreToAdd;
        scoreText.text = playerScore.ToString() + "/3";
        Debug.Log("Score added. Current score: " + playerScore);
        if (playerScore >= 3)
        {
            gameWon();
        }
    }

    // Restart the game by resetting score and maze
    public void restartGame()
    {
        StartCoroutine(loadGame());
    }
    private IEnumerator loadGame()
    {   
        audioSelect.time = 0.3f;
        audioSelect.Play();

        yield return new WaitForSeconds(audioSelect.clip.length - 0.9f);

        playerScore = 0;
        scoreText.text = playerScore.ToString() + "/3";
        gameWonScreen.SetActive(false);
        

        // Reset the maze
        MazeGenerator.Instance.ResetMaze();

        rat.ratIsAlive = true;
    }

    // Show game won screen
    public void gameWon()
    {
        gameWonScreen.SetActive(true);
        rat.ratIsAlive = false;
        audioWin.Play();
    }

    public void OnMenuClick()
    {
        StartCoroutine(LoadMenu());
    }
    private IEnumerator LoadMenu()
    {
        audioGame.Pause();

        audioSelect.time = 0.3f;
        audioSelect.Play();

        yield return new WaitForSeconds(audioSelect.clip.length - 0.9f);

        SceneManager.LoadScene("StartScene");
    }

}
