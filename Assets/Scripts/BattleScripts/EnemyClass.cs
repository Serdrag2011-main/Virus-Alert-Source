using UnityEngine;

public enum attackTypes
{
    Physic,
    Ranged,
    Heal,
    Defend
}


[System.Serializable]
public class attackInfo
{
    public string attackName;
    public int damage;
    public attackTypes type;
    [Range(-2, 2)]
    public int priority = 0;
}

public class charInfo
{
    public string enemyName;
    public float health;
    public Sprite sprite;
    public attackInfo[] attacks;
}

public class EnemyClass : MonoBehaviour
{

    public CameraHandlerScript chScript;

    public TurnHandlerScript thScript;

    public float healthbarPercentage;
    public float actualHealth;

    public PlayerClass[] playerRolesScripts;

    public RectTransform healthbar;
    public float healthbarSize;
    public SpriteRenderer spRenderer;

    public virtual void Attack()
    {
        thScript.enemyAttacks = new attackInfo[attacks.Length];
        for (int i = 0; i < attacks.Length; i++)
        {
            thScript.enemyAttacks[i] = attacks[i];
        }
    }

    public virtual void Setup()
    {
        spRenderer.sprite = sprite;
        actualHealth = health;
    }

    public virtual void preSetup()
    {
        healthbarSize = 100;
    }

    public virtual void healthUpdate()
    {
        healthbarPercentage = (actualHealth / health) * healthbarSize;
        healthbar.sizeDelta = new Vector2(healthbarPercentage, healthbar.sizeDelta.y);
        if (healthbarPercentage <= 0)
        {
            chScript.actualCam = 1;
            actualHealth = health;
        }
    }
}
