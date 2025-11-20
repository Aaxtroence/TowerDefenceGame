using UnityEngine;

[System.Serializable]
public class TowerLevelData
{
    public float damage;
    public float range;
    public float fireRate;
    public bool seeInvisible;
    public int upgradeCost;
    public int sellCost;

    [Header("Sprite for this level")]
    public Sprite sprite;
}
