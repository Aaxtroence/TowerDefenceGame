using UnityEngine;

public abstract class BaseTower : MonoBehaviour, ISelectable
{
    [HideInInspector] public Vector3 tilePosition;

    [Header("Tower Data")]
    public TowerData data;
    public int level = 0;

    protected bool isSelected;

    [Header("References")]
    [SerializeField] protected Transform towerSprite;
    protected SpriteRenderer towerSpriteRenderer;

    [SerializeField] protected Transform rangeCircle;
    protected SpriteRenderer rangeSprite;

    public TowerLevelData Current => data.levels[level];

    protected virtual void Awake()
    {
        if (towerSprite != null)
            towerSpriteRenderer = towerSprite.GetComponent<SpriteRenderer>();

        if (rangeCircle != null)
            rangeSprite = rangeCircle.GetComponent<SpriteRenderer>();

        UpdateSprite();
        UpdateRangeCircleSize();

        if (rangeCircle != null)
            rangeCircle.GetComponent<RangeTrigger>().Init(this);

        if (rangeSprite != null)
            rangeSprite.enabled = false;
    }

    #region Selection
    public virtual void OnSelect()
    {
        isSelected = true;
        TowerUI.Instance?.Show(this);

        if (rangeSprite != null)
            rangeSprite.enabled = true;
    }

    public virtual void OnDeselect()
    {
        isSelected = false;
        TowerUI.Instance?.Hide();

        if (rangeSprite != null)
            rangeSprite.enabled = false;
    }
    #endregion

    protected void UpdateRangeCircleSize()
    {
        if (rangeCircle != null)
            rangeCircle.localScale = new Vector3(Current.range, Current.range, 1f);
    }

    public virtual bool Upgrade()
    {
        if (level >= data.levels.Length - 1) return false;

        if (!PlayerMoney.Instance.Spend(Current.upgradeCost)) return false;

        level++;
        UpdateSprite();
        UpdateRangeCircleSize();
        TowerUI.Instance?.UpdateUI(this);
        return true;
    }

    public static void HideAllRanges()
    {
        foreach (var tower in FindObjectsOfType<BaseTower>())
        {
            if (tower.rangeSprite != null)
                tower.rangeSprite.enabled = false;
        }
    }

    public virtual void Sell()
    {
        PlayerMoney.Instance.Add(Current.sellCost);
        TowerUI.Instance?.Hide();
        TilePlacementManager.Instance.FreeTile(tilePosition, this);
        Destroy(gameObject);
    }


    protected void UpdateSprite()
    {
        if (towerSpriteRenderer != null)
            towerSpriteRenderer.sprite = Current.sprite;
    }
}
