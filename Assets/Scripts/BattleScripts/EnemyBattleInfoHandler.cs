using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using Sirenix.OdinInspector;

public enum Roles
{
    None,
    Player,
    Skullware,
}

public class EnemyBattleInfoHandler : MonoBehaviour
{
    public Roles enemyRole;

    [System.Serializable]
    public struct stats
    {
        public Roles linkedRole;
        public EnemyStats statistics;
    }

    [SerializeField] private List<stats> statsConfig = new List<stats>();

    private Dictionary<Roles, EnemyStats> statsDictionary;

    public EnemyStats actualStats;
    
    [Header("Info")]
    public string enemyName;
    public float health;
    public Sprite sprite;
    public attackInfo[] attacks;

    [Header("Health Additional Info")]
    public float healthbarPercentage;
    public float actualHealth;
    public float healthbarSize;

    [Header("References")]
    public CameraHandlerScript chScript;

    public TMP_Text enemyNametag;

    public TurnHandlerScript thScript;

    public RectTransform healthbar;
    public SpriteRenderer spRenderer;

    void Awake()
    {
        statsDictionary = new Dictionary<Roles, EnemyStats>();
        foreach (var stat in statsConfig)
        {
            if (stat.statistics != null && !statsDictionary.ContainsKey(stat.linkedRole))
            {
                statsDictionary.Add(stat.linkedRole, stat.statistics);
            }
        }
        
    }

    void Update()
    {
        if (actualStats != GetStatsForRole(enemyRole))
        {
            StartWithRole();
        }
    }

    public void StartWithRole()
    {
        actualStats = GetStatsForRole(enemyRole);

        if (actualStats == null) return;

        enemyName = actualStats.enemyName;
        enemyNametag.text = actualStats.enemyName;
        health = actualStats.health;
        sprite = actualStats.sprite;
        spRenderer.sprite = actualStats.sprite;
        attacks = actualStats.attacks;
        actualHealth = actualStats.actualHealth;
    }

    public EnemyStats GetStatsForRole(Roles role)
    {
        if (statsDictionary.TryGetValue(role, out EnemyStats statistics))
        {
            return statistics;
        }

        Debug.LogWarning($"No se encontró una ficha asignada para el rol: {role}");
        return null;
    }

    [Button("Test Damage")]
    public void TakeDamage(int damageTaken)
    {
        actualHealth = actualHealth - damageTaken;
        healthbarPercentage = actualHealth/health;
        healthbarSize = healthbarPercentage * 3.25f;
        healthbar.sizeDelta = new Vector2(healthbarSize, 0.25f);
    }
}
