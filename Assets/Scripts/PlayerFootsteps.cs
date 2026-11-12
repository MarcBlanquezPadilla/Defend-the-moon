using UnityEngine;

public class PlayerFootsteps : MonoBehaviour
{
    [Header("Configuracio de Passes")]
    [Tooltip("Distancia que cal caminar per fer sonar un pas (metres)")]
    [SerializeField] private float stepDistance = 1.2f;
    [Tooltip("Velocitat minima per considerar que el jugador camina")]
    [SerializeField] private float minMoveSpeed = 0.3f;

    private Vector3 lastPosition;
    private float accumulatedDistance = 0f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoAttach()
    {
        Camera cam = Camera.main;
        if (cam != null && cam.GetComponent<PlayerFootsteps>() == null)
        {
            cam.gameObject.AddComponent<PlayerFootsteps>();
        }
    }

    private void Start()
    {
        lastPosition = transform.position;
    }

    private void Update()
    {
        Vector3 currentPos = transform.position;

        // Moviment horitzontal en el pla XZ
        Vector2 prevXZ = new Vector2(lastPosition.x, lastPosition.z);
        Vector2 currXZ = new Vector2(currentPos.x, currentPos.z);
        float delta = Vector2.Distance(currXZ, prevXZ);

        // Si es un teleport o salt instantani gran (> 2.5 metres en 1 fotograma), no comptar com a pas
        if (delta > 2.5f)
        {
            accumulatedDistance = 0f;
            lastPosition = currentPos;
            return;
        }

        float speed = delta / Mathf.Max(Time.deltaTime, 0.0001f);
        if (speed >= minMoveSpeed)
        {
            accumulatedDistance += delta;
            if (accumulatedDistance >= stepDistance)
            {
                accumulatedDistance = 0f;
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayFootstep(currentPos);
                }
            }
        }
        else
        {
            accumulatedDistance = Mathf.Max(0f, accumulatedDistance - Time.deltaTime * 0.4f);
        }

        lastPosition = currentPos;
    }
}
