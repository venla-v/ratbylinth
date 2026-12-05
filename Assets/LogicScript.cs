using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using Unity.Cinemachine;

public class LogicScript : MonoBehaviour
{

    public int playerScore;
    public TextMeshProUGUI scoreText;
    public GameObject gameWonScreen;
    public PlayerMovement rat;

   [Header("Audio Stuff")]
    public AudioSource audioMenu;
    public AudioSource audioGame;
    public AudioSource audioWin;
    public AudioSource audioSelect;
    public bool soundOn;
    public ImageBounceScript audioOnBounce;
    public ImageBounceScript audioOffBounce;

    [Header("Rat Selection")]
    public GameObject[] ratPrefabs;
    public CinemachineCamera cameraRat;

    public GameObject pauseScreen;

    public GameObject pauseButton;

    void Awake()
    {
        if (ratPrefabs != null && ratPrefabs.Length > 0)
        {
            int index = Mathf.Clamp(StartMenuController.selectedRatIndex, 0, ratPrefabs.Length - 1);

            GameObject spawnedRat = Instantiate(ratPrefabs[index], Vector3.zero, Quaternion.identity);
            rat = spawnedRat.GetComponent<PlayerMovement>();

            MazeGenerator mazeGen = MazeGenerator.Instance != null 
                ? MazeGenerator.Instance 
                : FindAnyObjectByType<MazeGenerator>();

            if (mazeGen != null)
            {
                mazeGen.currentPlayer = spawnedRat;
            }

            if (cameraRat != null)
            {
                cameraRat.Follow = spawnedRat.transform;
            }
        }
    }

    void Start()
    {   
        soundOn = AudioListener.volume > 0f;

        if (rat == null)
        {
            GameObject existingPlayer = GameObject.FindGameObjectWithTag("Player");
            if (existingPlayer != null) rat = existingPlayer.GetComponent<PlayerMovement>();
        }

        audioPlay();
    }

    public void audioPlay()
    {   
        AudioListener.volume = soundOn ? 1f : 0f;

        if (soundOn)
        {
            if (!audioGame.isPlaying)
            {
                audioGame.Play();
            }
        }
        else
        {
            audioGame.Pause();
        }

        if (audioOnBounce != null) audioOnBounce.SetBouncing(soundOn);
        if (audioOffBounce != null) audioOffBounce.SetBouncing(!soundOn);
    }

     public void OnSoundOnClick()
    {
        StartCoroutine(SwitchSoundOn());
    }
    public void OnSoundOffClick()
    {
        soundOn = false;
        audioPlay();
    }

    private IEnumerator SwitchSoundOn()
    {
        soundOn = true;
        audioPlay();

        audioSelect.time = 0.3f;
        audioSelect.Play();

        yield return new WaitForSeconds(audioSelect.clip.length - 1f);
    }


    // Increase player score and check for win condition
    [ContextMenu("Incease Score")]
    public void addScore(int scoreToAdd)
    {
        playerScore = playerScore + scoreToAdd;
        scoreText.text = playerScore.ToString() + "/3";

        if (playerScore >= 3)
        {
            gameWon();
        }
    }

    public void OnPauseClick()
    {
        StartCoroutine(LoadPause());
    }
    private IEnumerator LoadPause()
    {

        if (soundOn)
        {
            audioSelect.time = 0.3f;
            audioSelect.Play();
            yield return new WaitForSeconds(audioSelect.clip.length - 1f);
        }

        rat.ratIsAlive = false;
        pauseScreen.SetActive(true);
        pauseButton.SetActive(false);
        audioPlay();
    }

    public void OnContinueClick()
    {
        StartCoroutine(ContinueGame());
    }
    private IEnumerator ContinueGame()
    {

        if (soundOn)
        {
            audioSelect.time = 0.3f;
            audioSelect.Play();
            yield return new WaitForSeconds(audioSelect.clip.length - 1f);
        }

        pauseScreen.SetActive(false);
        pauseButton.SetActive(true);
        rat.ratIsAlive = true;
    }


    // Restart the game by resetting score and maze
    public void restartGame()
    {
        StartCoroutine(loadGame());
    }
    private IEnumerator loadGame()
    {   
        if (soundOn)
        {
            audioSelect.time = 0.3f;
            audioSelect.Play();
            yield return new WaitForSeconds(audioSelect.clip.length - 1f);
        }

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

        if (soundOn) {
            audioWin.Play();
        }
    }

    public void OnMenuClick()
    {
        StartCoroutine(LoadMenu());
    }
    private IEnumerator LoadMenu()
    {
        if (soundOn)
        {
            audioGame.Pause();
            audioSelect.time = 0.3f;
            audioSelect.Play();
            yield return new WaitForSeconds(audioSelect.clip.length - 1f);
        }

        SceneManager.LoadScene("StartScene");
    }

}
