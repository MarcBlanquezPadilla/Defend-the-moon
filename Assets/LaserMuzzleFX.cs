using UnityEngine;

/// <summary>
/// Efecto de disparo de cañon laser sci-fi.
/// Ponlo en un objeto vacio colocado en la boca del cañon, con el eje Z (azul) apuntando hacia donde dispara.
/// Genera por codigo: destello, anillo de energia, chispas, bruma de energia y luz puntual.
/// Llama a Fire() cuando dispares.
/// </summary>
public class LaserMuzzleFX : MonoBehaviour
{
    [Header("Colores (HDR)")]
    [ColorUsage(true, true)] public Color coreColor = new Color(2.5f, 6f, 8f, 1f);
    [ColorUsage(true, true)] public Color glowColor = new Color(0.1f, 1.2f, 3f, 1f);
    [ColorUsage(true, true)] public Color sparkColor = new Color(1.5f, 4f, 6f, 1f);

    [Header("Escala general")]
    public float scale = 1f;

    [Header("Materiales (opcional, si estan vacios se crean con el shader SciFi/LaserParticleGlow)")]
    public Material glowMaterial;
    public Material ringMaterial;

    [Header("Luz")]
    public float lightIntensity = 8f;
    public float lightRange = 6f;
    public float lightDuration = 0.15f;

    [Header("Prueba en editor")]
    public bool autoFire = false;
    public float autoFireInterval = 1.2f;

    ParticleSystem flash, ring, sparks, mist;
    Light flashLight;
    float lightTimer;
    float nextAutoFire;

    void Awake()
    {
        EnsureMaterials();
        BuildFlash();
        BuildRing();
        BuildSparks();
        BuildMist();
        BuildLight();
    }

    void Update()
    {
        if (autoFire && Time.time >= nextAutoFire)
        {
            nextAutoFire = Time.time + autoFireInterval;
            Fire();
        }

        if (flashLight != null && lightTimer > 0f)
        {
            lightTimer -= Time.deltaTime;
            float k = Mathf.Clamp01(lightTimer / lightDuration);
            flashLight.intensity = lightIntensity * k * k;
            if (lightTimer <= 0f) flashLight.enabled = false;
        }
    }

    [ContextMenu("Fire")]
    public void Fire()
    {
        Restart(flash);
        Restart(ring);
        Restart(sparks);
        Restart(mist);

        if (flashLight != null)
        {
            flashLight.enabled = true;
            flashLight.intensity = lightIntensity;
            lightTimer = lightDuration;
        }
    }

    // ---------- Construccion ----------

    void EnsureMaterials()
    {
        if (glowMaterial == null)
        {
            var sh = Shader.Find("SciFi/LaserParticleGlow");
            if (sh == null) { Debug.LogError("No se encuentra el shader SciFi/LaserParticleGlow"); return; }
            glowMaterial = new Material(sh);
            glowMaterial.SetFloat("_Ring", 0f);
        }

        if (ringMaterial == null)
        {
            var sh = Shader.Find("SciFi/LaserParticleGlow");
            if (sh == null) return;
            ringMaterial = new Material(sh);
            ringMaterial.SetFloat("_Ring", 1f);
        }
    }

    ParticleSystem Create(string name, Material mat, float duration, ParticleSystemSimulationSpace space)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);

        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.duration = duration;
        main.loop = false;
        main.playOnAwake = false;
        main.simulationSpace = space;
        main.scalingMode = ParticleSystemScalingMode.Hierarchy;

        var em = ps.emission;
        em.rateOverTime = 0f;

        var r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = mat;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;

        return ps;
    }

    static Gradient FadeOut(Color tint)
    {
        var g = new Gradient();
        g.SetKeys(
            new[] { new GradientColorKey(tint, 0f), new GradientColorKey(tint, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.6f, 0.4f), new GradientAlphaKey(0f, 1f) }
        );
        return g;
    }

    void BuildFlash()
    {
        flash = Create("Flash", glowMaterial, 0.3f, ParticleSystemSimulationSpace.Local);

        var main = flash.main;
        main.startLifetime = 0.14f;
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(1.1f * scale, 1.6f * scale);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.startColor = coreColor;

        var shape = flash.shape;
        shape.enabled = false;

        flash.emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)1) });

        var sol = flash.sizeOverLifetime;
        sol.enabled = true;
        sol.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(
            new Keyframe(0f, 0.4f), new Keyframe(0.25f, 1f), new Keyframe(1f, 0f)));

        var col = flash.colorOverLifetime;
        col.enabled = true;
        col.color = new ParticleSystem.MinMaxGradient(FadeOut(Color.white));
    }

    void BuildRing()
    {
        ring = Create("EnergyRing", ringMaterial, 0.5f, ParticleSystemSimulationSpace.Local);

        var main = ring.main;
        main.startLifetime = 0.35f;
        main.startSpeed = 0f;
        main.startSize = 3f * scale;
        main.startColor = glowColor;

        var shape = ring.shape;
        shape.enabled = false;

        ring.emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)1) });

        // El anillo se orienta segun el transform: queda perpendicular al disparo
        var r = ring.GetComponent<ParticleSystemRenderer>();
        r.alignment = ParticleSystemRenderSpace.Local;

        var sol = ring.sizeOverLifetime;
        sol.enabled = true;
        sol.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(
            new Keyframe(0f, 0.1f, 0f, 4f), new Keyframe(1f, 1f)));

        var col = ring.colorOverLifetime;
        col.enabled = true;
        col.color = new ParticleSystem.MinMaxGradient(FadeOut(Color.white));
    }

    void BuildSparks()
    {
        sparks = Create("Sparks", glowMaterial, 0.8f, ParticleSystemSimulationSpace.World);

        var main = sparks.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.15f, 0.45f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(8f * scale, 22f * scale);
        main.startSize = new ParticleSystem.MinMaxCurve(0.04f * scale, 0.09f * scale);
        main.startColor = new ParticleSystem.MinMaxGradient(sparkColor, coreColor);

        var em = sparks.emission;
        em.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)28, (short)40) });

        var shape = sparks.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 20f;
        shape.radius = 0.04f * scale;

        // Frenado (efecto "drag")
        var lim = sparks.limitVelocityOverLifetime;
        lim.enabled = true;
        lim.limit = 1.5f;
        lim.dampen = 0.12f;

        var sol = sparks.sizeOverLifetime;
        sol.enabled = true;
        sol.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(
            new Keyframe(0f, 1f), new Keyframe(1f, 0f)));

        var col = sparks.colorOverLifetime;
        col.enabled = true;
        col.color = new ParticleSystem.MinMaxGradient(FadeOut(Color.white));

        var r = sparks.GetComponent<ParticleSystemRenderer>();
        r.renderMode = ParticleSystemRenderMode.Stretch;
        r.velocityScale = 0.04f;
        r.lengthScale = 2.5f;
        r.cameraVelocityScale = 0f;
    }

    void BuildMist()
    {
        mist = Create("EnergyMist", glowMaterial, 1f, ParticleSystemSimulationSpace.World);

        var main = mist.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.7f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(1f * scale, 3.5f * scale);
        main.startSize = new ParticleSystem.MinMaxCurve(0.25f * scale, 0.6f * scale);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        Color soft = glowColor; soft.a = 0.5f;
        main.startColor = soft;

        mist.emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)10, (short)16) });

        var shape = mist.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 12f;
        shape.radius = 0.08f * scale;

        var lim = mist.limitVelocityOverLifetime;
        lim.enabled = true;
        lim.limit = 0.3f;
        lim.dampen = 0.08f;

        var sol = mist.sizeOverLifetime;
        sol.enabled = true;
        sol.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(
            new Keyframe(0f, 0.5f), new Keyframe(1f, 1.6f)));

        var col = mist.colorOverLifetime;
        col.enabled = true;
        col.color = new ParticleSystem.MinMaxGradient(FadeOut(Color.white));
    }

    void BuildLight()
    {
        var go = new GameObject("MuzzleLight");
        go.transform.SetParent(transform, false);
        go.transform.localPosition = new Vector3(0f, 0f, 0.3f * scale);

        flashLight = go.AddComponent<Light>();
        flashLight.type = LightType.Point;
        flashLight.color = new Color(0.3f, 0.8f, 1f);
        flashLight.range = lightRange * scale;
        flashLight.intensity = 0f;
        flashLight.shadows = LightShadows.None;
        flashLight.enabled = false;
    }

    static void Restart(ParticleSystem ps)
    {
        if (ps == null) return;
        ps.Clear(true);
        ps.Play(true);
    }
}
