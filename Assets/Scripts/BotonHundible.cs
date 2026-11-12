using UnityEngine;

public class BotonHundible : MonoBehaviour
{
    [SerializeField] Transform visual;
    [SerializeField] float profundidad = 0.01f;
    [SerializeField] float velocidad = 20f;

    Vector3 posInicial;
    Vector3 objetivo;

    void Start()
    {
        if (visual == null) visual = transform;
        posInicial = visual.localPosition;
        objetivo = posInicial;
    }

    void Update()
    {
        visual.localPosition = Vector3.Lerp(visual.localPosition, objetivo, Time.deltaTime * velocidad);
    }

    public void Pulsar() { objetivo = posInicial + Vector3.down * profundidad; }
    public void Soltar() { objetivo = posInicial; }
}