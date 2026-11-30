using UnityEngine;

[CreateAssetMenu(fileName = "EnemyStats", menuName = "Stats/EnemyStats")]
public class EnemyStats : ScriptableObject
{
    [Header("Info")]
    public string enemyName;
    public float health;
    public Sprite sprite;
    public attackInfo[] attacks;

    [Header("Health Additional Info")]
    public float actualHealth;
}
