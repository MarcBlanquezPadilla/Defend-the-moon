using UnityEngine;

public class TeleportBehaviour : MonoBehaviour
{
    public void OnTeleport()
    {
        if (AudioManager.Instance)
            AudioManager.Instance.Play("teleport");
    }
}
