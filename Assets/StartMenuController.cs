using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;


public class StartMenuController : MonoBehaviour
{   
    public AudioSource audioSelect;
    public AudioSource audioMenu;
    
    public GameObject optionsScreen;

    public ImageBounceScript audioOnBounce;
    public ImageBounceScript audioOffBounce;
    public ImageBounceScript[] ratBounces;

    public static int selectedRatIndex = 0;

    public bool soundOn = true;

    void Start()
    {   
        soundOn = AudioListener.volume > 0f;
        audioPlay();
        UpdateRatBounces();
    }

    public void audioPlay()
    {   
        AudioListener.volume = soundOn ? 1f : 0f;

        if (soundOn)
        {
            if (!audioMenu.isPlaying)
            {
                audioMenu.Play();
            }
        }
        else
        {
            audioMenu.Pause();
        }

        if (audioOnBounce != null) audioOnBounce.SetBouncing(soundOn);
        if (audioOffBounce != null) audioOffBounce.SetBouncing(!soundOn);
    }

    public void SelectCharacter(int index)
    {
        selectedRatIndex = index;
        UpdateRatBounces();

        if (soundOn && audioSelect != null)
        {
            audioSelect.time = 0.3f;
            audioSelect.Play();
        }
    }

    private void UpdateRatBounces()
    {
        if (ratBounces == null) return;

        for (int i = 0; i < ratBounces.Length; i++)
        {
            if (ratBounces[i] != null)
            {
                ratBounces[i].SetBouncing(i == selectedRatIndex);
            }
        }
    }

    public void OnStartClick()
    {
        StartCoroutine(LoadGame());
    }
    private IEnumerator LoadGame()
    {
        if (soundOn)
        {   
            audioMenu.Pause();
            audioSelect.time = 0.3f;
            audioSelect.Play();
            yield return new WaitForSeconds(audioSelect.clip.length - 1.2f);
        }

        SceneManager.LoadScene("GameScene");
    }

    public void OnOptionsClick()
    {
        StartCoroutine(LoadOptions());
    }
    private IEnumerator LoadOptions()
    {

        if (soundOn)
        {
            audioSelect.time = 0.3f;
            audioSelect.Play();
            yield return new WaitForSeconds(audioSelect.clip.length - 1.7f);
        }

        optionsScreen.SetActive(true);
        audioPlay();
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

        yield return new WaitForSeconds(audioSelect.clip.length - 1.7f);
    }




    public void OnSaveClick()
    {
        StartCoroutine(SaveOptions());
    }
    private IEnumerator SaveOptions()
    {

        if (soundOn)
        {
            audioSelect.time = 0.3f;
            audioSelect.Play();
            yield return new WaitForSeconds(audioSelect.clip.length - 1.7f);
        }

        optionsScreen.SetActive(false);
    }


    public void OnExitClick()     {
        StartCoroutine(CloseGame());
    }
    private IEnumerator CloseGame()
    {
        audioMenu.Pause();

        if (soundOn)
        {
            audioSelect.time = 0.3f;
            audioSelect.Play();
            yield return new WaitForSeconds(audioSelect.clip.length - 1.2f);
        }

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}

