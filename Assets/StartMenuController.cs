using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;


public class StartMenuController : MonoBehaviour
{   
    public AudioSource audioSelect;
    public AudioSource audioMenu;

    public void OnStartClick()
    {
        StartCoroutine(LoadGame());
    }
    private IEnumerator LoadGame()
    {
        audioMenu.Pause();

        audioSelect.time = 0.3f;
        audioSelect.Play();

        yield return new WaitForSeconds(audioSelect.clip.length - 0.9f);

        SceneManager.LoadScene("GameScene");
    }

    public void OnExitClick()     {
        StartCoroutine(CloseGame());
    }
    private IEnumerator CloseGame()
    {
        audioMenu.Pause();

        audioSelect.time = 0.3f;
        audioSelect.Play();

        yield return new WaitForSeconds(audioSelect.clip.length - 0.9f);

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}

