using Oculus.Interaction;
using UnityEngine;

public class VRJoystick : MonoBehaviour, ITransformer
{
    [SerializeField] float maxAngle = 30f;
    [SerializeField] float returnSpeed = 12f;
    [SerializeField] float deadZone = 0.1f;

    IGrabbable _grabbable;
    bool _held;

    public Vector2 Value { get; private set; }

    public void Initialize(IGrabbable grabbable) => _grabbable = grabbable;
    public void BeginTransform() => _held = true;
    public void EndTransform() => _held = false;

    public bool IsHeld => _held;

    public void UpdateTransform()
    {
        Pose grabPose = _grabbable.GrabPoints[0];
        Transform t = _grabbable.Transform;
        Vector3 local = t.parent.InverseTransformPoint(grabPose.position) - t.localPosition;

        if (local.sqrMagnitude < 0.0001f) return;

        Quaternion target = Quaternion.FromToRotation(Vector3.up, local.normalized);
        t.localRotation = Quaternion.RotateTowards(Quaternion.identity, target, maxAngle);
    }

    void Update()
    {
        Transform t = transform;

        if (!_held)
            t.localRotation = Quaternion.Slerp(t.localRotation, Quaternion.identity,
                                               Time.deltaTime * returnSpeed);

        Vector3 up = t.localRotation * Vector3.up;
        float k = 1f / Mathf.Sin(maxAngle * Mathf.Deg2Rad);
        Vector2 v = new Vector2(up.x, up.z) * k;
        Value = v.magnitude < deadZone ? Vector2.zero : Vector2.ClampMagnitude(v, 1f);
    }
}
