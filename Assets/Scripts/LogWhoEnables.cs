using UnityEngine;

public class LogWhoEnables : MonoBehaviour
{
    void OnEnable()
    {
        Debug.Log("[" + name + "] activado por:\n" + System.Environment.StackTrace);
    }
}
