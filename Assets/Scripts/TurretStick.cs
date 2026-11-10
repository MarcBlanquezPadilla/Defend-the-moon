using UnityEngine;

public class TurretStick : MonoBehaviour
{
    [SerializeField] VRJoystick joystick;
    [SerializeField] GunController turret;

    [Header("Ajustes")]
    [SerializeField] bool invertHorizontal = false;
    [SerializeField] bool invertVertical = false;
    [SerializeField] AnimationCurve response = AnimationCurve.Linear(0, 0, 1, 1);

    void Update()
    {
        if (joystick == null || turret == null) return;

        Vector2 v = joystick.Value;

        float h = ApplyCurve(v.x) * (invertHorizontal ? -1f : 1f);
        float vert = ApplyCurve(v.y) * (invertVertical ? -1f : 1f);

        turret.MoveHorizontal(h);
        turret.MoveVertical(vert);

        if (joystick.IsHeld)
        {
            bool trigger = joystick.IsHeld &&
            (OVRInput.Get(OVRInput.Button.PrimaryIndexTrigger, OVRInput.Controller.LTouch) ||
             OVRInput.Get(OVRInput.Button.PrimaryIndexTrigger, OVRInput.Controller.RTouch));

            turret.SetFiring(trigger);
        }
    }

    float ApplyCurve(float value)
    {
        return Mathf.Sign(value) * response.Evaluate(Mathf.Abs(value));
    }
}