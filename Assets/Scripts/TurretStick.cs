using UnityEngine;

public class TurretStick : MonoBehaviour
{
    [SerializeField] private VRJoystick joystick;
    [SerializeField] private GunController turret;

    [Header("Ajustes")]
    [SerializeField] private bool invertHorizontal = false;
    [SerializeField] private bool invertVertical = false;
    [SerializeField] private AnimationCurve response = AnimationCurve.Linear(0, 0, 1, 1);

    private void Update()
    {
        if (joystick == null || turret == null) return;

        Vector2 v = joystick.Value;

        float h = ApplyCurve(v.x) * (invertHorizontal ? -1f : 1f);
        float vert = ApplyCurve(v.y) * (invertVertical ? -1f : 1f);

        turret.MoveHorizontal(h);
        turret.MoveVertical(vert);

        bool triggerPressed = OVRInput.Get(OVRInput.Button.PrimaryIndexTrigger, OVRInput.Controller.LTouch) ||
                             OVRInput.Get(OVRInput.Button.PrimaryIndexTrigger, OVRInput.Controller.RTouch) ||
                             Input.GetMouseButton(0);

        if (triggerPressed && joystick.IsHeld)
        {
            turret.Shoot();
        }
    }

    private float ApplyCurve(float value)
    {
        return Mathf.Sign(value) * response.Evaluate(Mathf.Abs(value));
    }
}