using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [System.Serializable]
    public class Sound
    {
        public string key;
        public AudioClip[] clips;
        [Range(0f, 1f)] public float volume = 1f;
        [Range(0f, 0.5f)] public float pitchVariation = 0f;
        public bool loop;
    }

    [Header("Sonidos")]
    [SerializeField] List<Sound> sounds = new();

    [Header("Pool de AudioSources")]
    [SerializeField] int poolSize = 16;
    [SerializeField] bool stealOldestIfFull = true;
    [SerializeField] AudioMixerGroup outputGroup;

    [Header("Sonido 3D")]
    [SerializeField] float minDistance = 1f;
    [SerializeField] float maxDistance = 30f;

    [Header("Volumen general")]
    [Range(0f, 1f)] public float masterVolume = 1f;

    AudioSource[] sources;
    float[] startTimes;
    string[] playingKeys;
    readonly Dictionary<string, Sound> byKey = new();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        foreach (var s in sounds)
        {
            if (string.IsNullOrEmpty(s.key)) continue;
            if (byKey.ContainsKey(s.key)) Debug.LogWarning($"AudioManager: key repetida '{s.key}'");
            byKey[s.key] = s;
        }

        sources = new AudioSource[poolSize];
        startTimes = new float[poolSize];
        playingKeys = new string[poolSize];

        for (int i = 0; i < poolSize; i++)
        {
            var go = new GameObject($"Source_{i}");
            go.transform.SetParent(transform);

            var src = go.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.minDistance = minDistance;
            src.maxDistance = maxDistance;
            src.rolloffMode = AudioRolloffMode.Linear;
            if (outputGroup != null) src.outputAudioMixerGroup = outputGroup;

            sources[i] = src;
        }
    }


    public AudioSource Play(string key, Vector3? position = null, float volumeMultiplier = 1f, float pitch = 1f)
    {
        if (!byKey.TryGetValue(key, out var sound) || sound.clips == null || sound.clips.Length == 0)
        {
            return null;
        }

        int i = GetFreeIndex();
        if (i < 0) return null;

        var src = sources[i];
        src.Stop();
        src.clip = sound.clips[Random.Range(0, sound.clips.Length)];
        src.volume = sound.volume * volumeMultiplier * masterVolume;
        src.pitch = pitch * (1f + Random.Range(-sound.pitchVariation, sound.pitchVariation));
        src.loop = sound.loop;

        if (position.HasValue)
        {
            src.transform.position = position.Value;
            src.spatialBlend = 1f;
        }
        else
        {
            src.spatialBlend = 0f;
        }

        src.Play();
        startTimes[i] = Time.unscaledTime;
        playingKeys[i] = key;
        return src;
    }

    int GetFreeIndex()
    {
        for (int i = 0; i < sources.Length; i++)
            if (!sources[i].isPlaying) return i;


        if (!stealOldestIfFull) return -1;

        int oldest = 0;
        for (int i = 1; i < sources.Length; i++)
            if (startTimes[i] < startTimes[oldest]) oldest = i;
        return oldest;
    }

    public void Stop(string key)
    {
        for (int i = 0; i < sources.Length; i++)
            if (playingKeys[i] == key && sources[i].isPlaying)
                sources[i].Stop();
    }

    public void StopAll()
    {
        foreach (var s in sources) s.Stop();
    }

    public bool IsPlaying(string key)
    {
        for (int i = 0; i < sources.Length; i++)
            if (playingKeys[i] == key && sources[i].isPlaying) return true;
        return false;
    }
}