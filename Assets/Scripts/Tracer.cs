using UnityEngine;

public class Tracer : MonoBehaviour
{
    [SerializeField] float speed = 300f;
    Vector3 end;

    public void Fire(Vector3 start, Vector3 end)
    {
        transform.position = start;
        this.end = end;
        transform.rotation = Quaternion.LookRotation(end - start);
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, end, speed * Time.deltaTime);
        if (transform.position == end) Destroy(gameObject);
    }
}
