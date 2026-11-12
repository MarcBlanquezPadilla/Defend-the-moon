using UnityEngine;

[CreateAssetMenu(menuName = "Narrator/Line Bank")]
public class NarratorLineBank : ScriptableObject
{
    public string eventId;
    [TextArea] public string[] variants;
    public int priority = 0;
    public float cooldown = 5f;
}
