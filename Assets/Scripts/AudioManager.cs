using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    public AudioSource musicSource;
    public string menuSceneName = "MainMenu";

    [Range(0f, 1f)] public float musicBaseVolume = 0.6f;

    [Header("Music")]
    public AudioClip menuMusic;
    public AudioClip levelMusic;

    [Header("Player")]
    public AudioClip footstepSound;
    public AudioClip jumpSound;
    public AudioClip landSound;
    public AudioClip bounceSound;
    public AudioClip gameOverSound;

    [Header("Slime")]
    public AudioClip slimeEnterSound;
    public AudioClip slimeExitSound;

    [Header("UI")]
    public AudioClip clickSound;

    public float MusicVolume { get; private set; }
    public float SFXVolume { get; private set; }

    AudioSource[] pool = new AudioSource[8];
    int next;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        for (int i = 0; i < pool.Length; i++)
        {
            pool[i] = gameObject.AddComponent<AudioSource>();
            pool[i].playOnAwake = false;
        }

        MusicVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);
        SFXVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);
        musicSource.volume = MusicVolume * musicBaseVolume;

        SceneManager.sceneLoaded += OnSceneLoaded;
        UpdateMusic(SceneManager.GetActiveScene().name);
    }

    void OnDestroy()
    {
        if (Instance == this)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateMusic(scene.name);
    }

    void UpdateMusic(string sceneName)
    {
        AudioClip clip = sceneName == menuSceneName ? menuMusic : levelMusic;

        if (clip == null || (musicSource.clip == clip && musicSource.isPlaying))
            return;

        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlaySFX(AudioClip clip, float volume = 1f, float pitchVariation = 0f)
    {
        if (clip == null)
            return;

        AudioSource source = pool[next];
        next = (next + 1) % pool.Length;

        source.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
        source.PlayOneShot(clip, volume * SFXVolume);
    }

    public void SetMusicVolume(float value)
    {
        MusicVolume = value;
        musicSource.volume = value * musicBaseVolume;
        PlayerPrefs.SetFloat("MusicVolume", value);
    }

    public void SetSFXVolume(float value)
    {
        SFXVolume = value;
        PlayerPrefs.SetFloat("SFXVolume", value);
    }
}