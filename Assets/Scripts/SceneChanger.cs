using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    public static SceneChanger Instance { get; private set; }

    static bool startClosed;

    [SerializeField] UnityEngine.UI.Graphic graphic;
    [SerializeField] float duration = 0.6f;
    [SerializeField] AnimationCurve curve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    [SerializeField] bool fadeInOnStart = true;

    const float OpenRadius = 1.2f;
    static readonly int RadiusId = Shader.PropertyToID("_Radius");

    Material mat;
    Coroutine running;

    void Awake()
    {
        Instance = this;

        mat = new Material(graphic.material);
        graphic.material = mat;

        SetRadius(startClosed || fadeInOnStart ? 0f : OpenRadius);
    }

    void Start()
    {
        if (startClosed || fadeInOnStart)
        {
            startClosed = false;
            StartCoroutine(FadeInWhenStable());
        }
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
        if (mat != null) Destroy(mat);
    }

    public void FadeIn(Action onDone = null) => Run(0f, OpenRadius, onDone);
    public void FadeOut(Action onDone = null) => Run(OpenRadius, 0f, onDone);

    void Run(float from, float to, Action onDone)
    {
        if (running != null) StopCoroutine(running);
        running = StartCoroutine(Animate(from, to, onDone));
    }

    IEnumerator Animate(float from, float to, Action onDone)
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Mathf.Min(Time.unscaledDeltaTime, 0.05f) / duration;
            SetRadius(Mathf.Lerp(from, to, curve.Evaluate(Mathf.Clamp01(t))));
            yield return null;
        }
        SetRadius(to);
        running = null;
        onDone?.Invoke();
    }

    IEnumerator FadeInWhenStable()
    {
        int stableFrames = 0;
        float timeout = 3f;

        while (stableFrames < 10 && timeout > 0f)
        {
            float dt = Time.unscaledDeltaTime;
            timeout -= dt;
            stableFrames = dt < 0.025f ? stableFrames + 1 : 0;
            yield return null;
        }

        FadeIn();
    }

    void SetRadius(float r)
    {
        mat.SetFloat(RadiusId, r);
        graphic.enabled = r < OpenRadius - 0.01f;
    }


    public void LoadScene(string sceneName, float time = 0f) => StartCoroutine(LoadRoutine(sceneName, time));

    IEnumerator LoadRoutine(string sceneName, float time = 0f)
    {
        yield return new WaitForSeconds(time);

        var op = SceneManager.LoadSceneAsync(sceneName);
        op.allowSceneActivation = false;

        bool closed = false;
        FadeOut(() => closed = true);

        while (!closed || op.progress < 0.9f) yield return null;

        startClosed = true;
        op.allowSceneActivation = true;
    }
}
