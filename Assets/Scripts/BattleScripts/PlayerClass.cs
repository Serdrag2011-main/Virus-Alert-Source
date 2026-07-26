using UnityEngine;
using TMPro;
using UnityEngine.UI;

public enum itemTypes
{
    Healing,
    Utility
}

public class PlayerClass : MonoBehaviour
{
    [System.Serializable]
    public class itemInfo
    {
        public string itemName;
        public int healing;
        public itemTypes type;
    }

    public float health;
    public Sprite sprite;
    public attackInfo[] attacks;

    public CameraHandlerScript chScript;

    public TurnHandlerScript thScript;

    public EnemyClass[] enemyRolesScripts;
    public EnemyBattleInfoHandler battleInfo;
    public itemInfo[] inventory;
    
    public GameObject[] attackButtonsObj;
    public Button[] attackButtonsInt;
    public TextMeshProUGUI[] attackButtonsText;
    
    public GameObject[] itemButtonsObj;
    public Button[] itemButtonsInt;
    public TextMeshProUGUI[] itemButtonsText;

    public float healthbarPercentage;
    public float actualHealth;
    public RectTransform healthbar;
    public float healthbarSize;

    public SpriteRenderer spRenderer;

    public virtual void PlayerAttack(attackInfo selectedAttack)
    {
        thScript.plyrAttack = selectedAttack;
        thScript.enabled = true;
    }

    public virtual void useItem(itemInfo item)
    {
        switch (item.type)
        {
            case itemTypes.Healing:
                actualHealth += item.healing;
                break;
        }
    }

    public virtual void Setup()
    {
        spRenderer.sprite = sprite;
    }

    public virtual void preSetup()
    {
        healthbarSize = 100;
    }

    public virtual void healthUpdate()
    {
        healthbarPercentage = (actualHealth / health) * healthbarSize;
        healthbar.sizeDelta = new Vector2(healthbarPercentage, healthbar.sizeDelta.y);
        if (actualHealth <= 0)
        {
            chScript.actualCam = 5;
        }
    }
}
