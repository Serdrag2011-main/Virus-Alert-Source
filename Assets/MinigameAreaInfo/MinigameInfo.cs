using UnityEngine;

[CreateAssetMenu(fileName = "MinigameInfo", menuName = "Minigames/MinigameTemplate")]
public class MinigameInfo : ScriptableObject
{
    [Header("Info")]
    public Vector2 bckSize;
    public Vector2 size;
}
