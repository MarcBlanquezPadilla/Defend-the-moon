using UnityEngine;

public class AudioManager : MonoBehaviour
{
    private static AudioManager _instance;
    public static AudioManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<AudioManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("AudioManager");
                    _instance = go.AddComponent<AudioManager>();
                    DontDestroyOnLoad(go);
                }
            }
            return _instance;
        }
    }

    [Header("Audio Clips")]
    [SerializeField] private AudioClip backgroundMusic;
    [SerializeField] private AudioClip buttonPressedSound;
    [SerializeField] private AudioClip turretShotSound;
    [SerializeField] private AudioClip startingWaveSound;
    [SerializeField] private AudioClip footstepSound;
    [SerializeField] private AudioClip teleportSound;

    [Header("Volumes")]
    [SerializeField, Range(0f, 1f)] private float musicVolume = 0.35f;
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.85f;
    [SerializeField, Range(0f, 1f)] private float footstepVolume = 0.45f;
    [SerializeField, Range(0f, 1f)] private float teleportVolume = 0.8f;

    private AudioSource musicSource;
    private AudioSource sfxSource2D;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoInitialize()
    {
        if (_instance == null)
        {
            _instance = FindObjectOfType<AudioManager>();
            if (_instance == null)
            {
                GameObject go = new GameObject("AudioManager");
                _instance = go.AddComponent<AudioManager>();
                DontDestroyOnLoad(go);
            }
        }
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);

        LoadClipsIfNeeded();

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.volume = musicVolume;
        musicSource.spatialBlend = 0f;

        sfxSource2D = gameObject.AddComponent<AudioSource>();
        sfxSource2D.loop = false;
        sfxSource2D.playOnAwake = false;
        sfxSource2D.volume = sfxVolume;
        sfxSource2D.spatialBlend = 0f;

        PlayMusic();
    }

    private void LoadClipsIfNeeded()
    {
#if UNITY_EDITOR
        if (backgroundMusic == null)
            backgroundMusic = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/SFX/background.wav");
        if (buttonPressedSound == null)
            buttonPressedSound = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/SFX/button_pressed.wav");
        if (turretShotSound == null)
            turretShotSound = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/SFX/turret_shot.wav");
        if (startingWaveSound == null)
            startingWaveSound = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/SFX/starting_wave.wav");
        if (footstepSound == null)
            footstepSound = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/SFX/footsteps.wav");
        if (teleportSound == null)
            teleportSound = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/SFX/teleport.wav");
#endif
    }

    public void PlayMusic()
    {
        if (musicSource == null) return;
        if (backgroundMusic != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.volume = musicVolume;
            if (!musicSource.isPlaying)
            {
                musicSource.Play();
            }
        }
    }

    public void StopMusic()
    {
        if (musicSource != null && musicSource.isPlaying)
        {
            musicSource.Stop();
        }
    }

    public void PlayButtonPressed(Vector3? position = null)
    {
        if (buttonPressedSound == null) return;

        if (position.HasValue)
        {
            AudioSource.PlayClipAtPoint(buttonPressedSound, position.Value, sfxVolume);
        }
        else if (sfxSource2D != null)
        {
            sfxSource2D.PlayOneShot(buttonPressedSound, sfxVolume);
        }
    }

    public void PlayStartingWave()
    {
        if (startingWaveSound == null) return;

        if (sfxSource2D != null)
        {
            sfxSource2D.PlayOneShot(startingWaveSound, sfxVolume);
        }
    }

    public void PlayTurretShot(Vector3? position = null)
    {
        if (turretShotSound == null) return;

        if (position.HasValue)
        {
            AudioSource.PlayClipAtPoint(turretShotSound, position.Value, sfxVolume);
        }
        else if (sfxSource2D != null)
        {
            sfxSource2D.PlayOneShot(turretShotSound, sfxVolume);
        }
    }

    public void PlayFootstep(Vector3? position = null)
    {
        if (footstepSound == null) return;

        if (position.HasValue)
        {
            AudioSource.PlayClipAtPoint(footstepSound, position.Value, footstepVolume);
        }
        else if (sfxSource2D != null)
        {
            sfxSource2D.pitch = Random.Range(0.92f, 1.08f);
            sfxSource2D.PlayOneShot(footstepSound, footstepVolume);
            sfxSource2D.pitch = 1f;
        }
    }

    public void PlayTeleport(Vector3? position = null)
    {
        if (teleportSound == null) return;

        if (position.HasValue)
        {
            AudioSource.PlayClipAtPoint(teleportSound, position.Value, teleportVolume);
        }
        else if (sfxSource2D != null)
        {
            sfxSource2D.PlayOneShot(teleportSound, teleportVolume);
        }
    }
}
