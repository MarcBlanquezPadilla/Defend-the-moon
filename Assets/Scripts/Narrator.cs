using System.Collections.Generic;
using Meta.XR.BuildingBlocks.AIBlocks;
using UnityEngine;
using UnityEngine.Events;

public class Narrator : MonoBehaviour
{
    public static Narrator Instance { get; private set; }

    [SerializeField] TextToSpeechAgent agent;
    [SerializeField] AudioSource audioSource;
    [SerializeField] List<NarratorLineBank> banks;
    [SerializeField] float globalCooldown = 2f;
    public UnityEvent<string> OnSubtitle;

    readonly Dictionary<string, NarratorLineBank> byId = new();
    readonly Dictionary<string, float> lastUsed = new();
    readonly Dictionary<string, int> lastVariant = new();
    readonly Dictionary<string, AudioClip> cache = new();

    string pendingText;
    bool requesting;
    int currentPriority;
    float lastSpoke = float.NegativeInfinity;

    bool Busy => requesting || audioSource.isPlaying;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        foreach (var b in banks) byId[b.eventId] = b;
        
    }

    void OnEnable()
    {
        agent.onClipReady.AddListener(OnClipReady);
        agent.onSpeakFinished.AddListener(OnFinished);
    }

    void OnDisable()
    {
        agent.onClipReady.RemoveListener(OnClipReady);
        agent.onSpeakFinished.RemoveListener(OnFinished);
    }

    void OnClipReady(AudioClip clip)
    {
        if (pendingText != null) cache[pendingText] = clip;
        requesting = false;
    }

    void OnFinished() => requesting = false;

    public void Say(string eventId)
    {
        if (!byId.TryGetValue(eventId, out var bank) || bank.variants.Length == 0) return;

        if (lastUsed.TryGetValue(eventId, out float t) && Time.time - t < bank.cooldown) return;
        if (Busy && bank.priority <= currentPriority) return;
        if (!Busy && Time.time - lastSpoke < globalCooldown && bank.priority < 5) return;

        if (audioSource.isPlaying) audioSource.Stop();

        string line = PickVariant(bank);
        currentPriority = bank.priority;
        lastUsed[eventId] = Time.time;
        lastSpoke = Time.time;
        OnSubtitle?.Invoke(line);

        if (cache.TryGetValue(line, out var clip))
        {
            audioSource.clip = clip;
            audioSource.Play();
        }
        else
        {
            pendingText = line;
            requesting = true;
            agent.SpeakText(line);
        }
    }

    string PickVariant(NarratorLineBank bank)
    {
        int n = bank.variants.Length;
        int i = Random.Range(0, n);
        if (n > 1 && lastVariant.TryGetValue(bank.eventId, out int last) && i == last)
            i = (i + 1) % n;
        lastVariant[bank.eventId] = i;
        return bank.variants[i];
    }
}