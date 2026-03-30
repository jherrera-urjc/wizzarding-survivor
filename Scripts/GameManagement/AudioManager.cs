using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    public AudioSource music;
    public AudioSource sfx;

    public AudioClip backgroundMenu;
    public AudioClip backgroundGame;
    public AudioClip backgroundGameOver;

    public AudioClip arcanFire;
    public AudioClip arcanCollide;

    public AudioClip selectionUI;

    public AudioClip levelUp;
    public AudioClip healing;

    public AudioClip darkOrb;

    private bool isSFXActive = true;
    private bool isMusicActive = true;


    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        music.Stop();
        switch (scene.name)
        {
            case "MainMenuScene":
                if (isMusicActive)
                {
                    music.clip = backgroundMenu;
                    music.loop = true;
                    music.Play();
                }
                break;
            case "GameOverScene":
                if (isMusicActive)
                {
                    music.clip = backgroundGameOver;
                    music.loop = true;
                    music.Play();
                }
                break;
            default:
                if (isMusicActive)
                {
                    music.clip = backgroundGame;
                    music.loop = true;
                    music.Play();
                }
                break;
        }
    }

    private void Start()
    {
        music.clip = backgroundMenu;
        PlayMusic();
    }

    public void PlayMusic()
    {
        if (isMusicActive)
        {
            music.loop = true;
            music.Play();
        }
    }

    public void PauseMusic()
    {
        if (music.isPlaying)
        {
            music.Pause();
        }

    }

    public void UnPauseMusic()
    {
        if (isMusicActive && music.isPlaying)
        {
            music.UnPause();
            return;
        }
        
        music.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (isSFXActive)
        {
            sfx.PlayOneShot(clip);
        }
    }

    public bool GetIsMusicActive()
    {
        return isMusicActive;
    }

    public bool GetIsSFXActive()
    {
        return isSFXActive;
    }

    public void SetIsMusicAtive(bool value)
    {
       isMusicActive = value;
    }

    public void SetIsSFXAtive(bool value)
    {
        isSFXActive = value;
    }

}
