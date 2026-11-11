#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

// Colocar en Assets/Editor/ImpactFxCreator.cs
// Menu: Tools > VFX > Ground Impact Creator
public class ImpactFxCreator : EditorWindow
{
    const string Folder = "Assets/VFX";
    const string PrefabName = "GroundImpact";

    float scale = 1f;
    Color flashColor = new Color(1f, 0.85f, 0.5f, 1f);
    Color sparkColor = new Color(1f, 0.6f, 0.15f, 1f);
    Color dustColor = new Color(0.6f, 0.55f, 0.48f, 0.6f);
    Color debrisColor = new Color(0.25f, 0.2f, 0.17f, 1f);
    int sparkCount = 12;
    int dustCount = 6;
    int debrisCount = 5;
    float duration = 1.2f;

    [MenuItem("Tools/VFX/Ground Impact Creator")]
    static void Open() => GetWindow<ImpactFxCreator>("Ground Impact");

    void OnGUI()
    {
        EditorGUILayout.LabelField("Ajustes", EditorStyles.boldLabel);
        scale = EditorGUILayout.Slider("Escala", scale, 0.2f, 5f);
        duration = EditorGUILayout.Slider("Duracion total", duration, 0.5f, 3f);
        flashColor = EditorGUILayout.ColorField("Destello", flashColor);
        sparkColor = EditorGUILayout.ColorField("Chispas", sparkColor);
        dustColor = EditorGUILayout.ColorField("Polvo", dustColor);
        debrisColor = EditorGUILayout.ColorField("Escombros", debrisColor);
        sparkCount = EditorGUILayout.IntSlider("Num. chispas", sparkCount, 0, 40);
        dustCount = EditorGUILayout.IntSlider("Num. polvo", dustCount, 0, 20);
        debrisCount = EditorGUILayout.IntSlider("Num. escombros", debrisCount, 0, 20);

        EditorGUILayout.Space();
        if (GUILayout.Button("Crear / actualizar prefab", GUILayout.Height(32)))
            Create();
    }

    void Create()
    {
        EnsureFolder(Folder);
        EnsureFolder(Folder + "/Generated");

        Texture2D tex = GetSoftCircle();
        Material add = GetMaterial("Impact_Additive", true, tex);
        Material alpha = GetMaterial("Impact_Alpha", false, tex);

        var root = new GameObject(PrefabName);

        // Raiz: destello. Su duracion cubre a los hijos para que el callback de parada espere a todos.
        var flash = root.AddComponent<ParticleSystem>();
        Setup(flash, duration, 0.1f, flashColor, 1f * scale, add);
        var fs = flash.sizeOverLifetime; fs.enabled = true;
        fs.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0, 1, 1, 0));
        Burst(flash, 1);
        Shape(flash, false, 0, 0);

        // Chispas
        var sparks = Child(root, "Sparks");
        Setup(sparks, duration, 0.45f, sparkColor, 0.05f * scale, add);
        var sm = sparks.main;
        sm.startLifetime = new ParticleSystem.MinMaxCurve(0.3f, 0.6f);
        sm.startSpeed = new ParticleSystem.MinMaxCurve(3f * scale, 7f * scale);
        sm.startSize = new ParticleSystem.MinMaxCurve(0.03f * scale, 0.06f * scale);
        sm.gravityModifier = 1.5f;
        Burst(sparks, sparkCount);
        Shape(sparks, true, 35f, 0.02f * scale);
        var sr = sparks.GetComponent<ParticleSystemRenderer>();
        sr.renderMode = ParticleSystemRenderMode.Stretch;
        sr.lengthScale = 2f;
        sr.velocityScale = 0.05f;
        FadeOut(sparks, sparkColor, Color.red);
        ShrinkOverLife(sparks, 1f, 0f);

        // Polvo
        var dust = Child(root, "Dust");
        Setup(dust, duration, 0.9f, dustColor, 0.4f * scale, alpha);
        var dm = dust.main;
        dm.startLifetime = new ParticleSystem.MinMaxCurve(0.6f, 1f);
        dm.startSpeed = new ParticleSystem.MinMaxCurve(0.3f * scale, 1f * scale);
        dm.startSize = new ParticleSystem.MinMaxCurve(0.3f * scale, 0.5f * scale);
        dm.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        dm.gravityModifier = -0.05f;
        Burst(dust, dustCount);
        Shape(dust, true, 60f, 0.1f * scale);
        FadeOut(dust, dustColor, dustColor);
        ShrinkOverLife(dust, 0.4f, 1.5f);
        var dr = dust.rotationOverLifetime; dr.enabled = true;
        dr.z = new ParticleSystem.MinMaxCurve(-0.6f, 0.6f);

        // Escombros
        var debris = Child(root, "Debris");
        Setup(debris, duration, 0.8f, debrisColor, 0.04f * scale, alpha);
        var bm = debris.main;
        bm.startLifetime = new ParticleSystem.MinMaxCurve(0.6f, 1f);
        bm.startSpeed = new ParticleSystem.MinMaxCurve(2f * scale, 4f * scale);
        bm.startSize = new ParticleSystem.MinMaxCurve(0.02f * scale, 0.05f * scale);
        bm.gravityModifier = 3f;
        Burst(debris, debrisCount);
        Shape(debris, true, 50f, 0.03f * scale);
        FadeOut(debris, debrisColor, debrisColor);

        // Reciclado por el PoolManager
        root.AddComponent<PooledParticle>();

        string path = $"{Folder}/{PrefabName}.prefab";
        var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
        DestroyImmediate(root);
        AssetDatabase.SaveAssets();
        EditorGUIUtility.PingObject(prefab);
        Selection.activeObject = prefab;
        Debug.Log($"Prefab creado en {path}");
    }

    // ---------- Helpers de particulas ----------

    static ParticleSystem Child(GameObject parent, string name)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        return go.AddComponent<ParticleSystem>();
    }

    static void Setup(ParticleSystem ps, float duration, float lifetime, Color color, float size, Material mat)
    {
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.duration = duration;
        main.loop = false;
        main.playOnAwake = false;
        main.startLifetime = lifetime;
        main.startColor = color;
        main.startSize = size;
        main.startSpeed = 0f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 50;

        var em = ps.emission;
        em.rateOverTime = 0f;

        ps.GetComponent<ParticleSystemRenderer>().sharedMaterial = mat;
    }

    static void Burst(ParticleSystem ps, int count)
    {
        var em = ps.emission;
        em.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });
    }

    // El cono apunta a +Z: el prefab se spawnea con LookRotation(hit.normal)
    static void Shape(ParticleSystem ps, bool enabled, float angle, float radius)
    {
        var sh = ps.shape;
        sh.enabled = enabled;
        if (!enabled) return;
        sh.shapeType = ParticleSystemShapeType.Cone;
        sh.angle = angle;
        sh.radius = radius;
    }

    static void FadeOut(ParticleSystem ps, Color from, Color to)
    {
        var col = ps.colorOverLifetime;
        col.enabled = true;
        var g = new Gradient();
        g.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.Lerp(Color.white, to, 0.5f), 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.8f, 0.3f), new GradientAlphaKey(0f, 1f) });
        col.color = g;
    }

    static void ShrinkOverLife(ParticleSystem ps, float start, float end)
    {
        var s = ps.sizeOverLifetime;
        s.enabled = true;
        s.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0, start, 1, end));
    }

    // ---------- Texturas y materiales ----------

    static Texture2D GetSoftCircle()
    {
        string path = Folder + "/Generated/SoftCircle.png";
        var existing = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (existing != null) return existing;

        const int n = 64;
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(n / 2f, n / 2f)) / (n / 2f);
                float a = Mathf.Pow(Mathf.Clamp01(1f - d), 2f);
                t.SetPixel(x, y, new Color(1, 1, 1, a));
            }
        t.Apply();
        File.WriteAllBytes(path, t.EncodeToPNG());
        DestroyImmediate(t);
        AssetDatabase.ImportAsset(path);

        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        imp.alphaIsTransparency = true;
        imp.mipmapEnabled = false;
        imp.wrapMode = TextureWrapMode.Clamp;
        imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    static Material GetMaterial(string name, bool additive, Texture2D tex)
    {
        string path = $"{Folder}/Generated/{name}.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);

        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (shader == null) shader = Shader.Find("Particles/Standard Unlit");
        if (shader == null) shader = Shader.Find("Sprites/Default");

        if (mat == null)
        {
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, path);
        }
        else mat.shader = shader;

        if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", tex);
        if (mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", tex);
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", Color.white);

        // Transparente (URP Particles Unlit)
        if (mat.HasProperty("_Surface"))
        {
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", additive ? 2f : 0f);
            mat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", additive
                ? (float)UnityEngine.Rendering.BlendMode.One
                : (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_ZWrite", 0f);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        }

        EditorUtility.SetDirty(mat);
        return mat;
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace("\\", "/");
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
    }
}
#endif
