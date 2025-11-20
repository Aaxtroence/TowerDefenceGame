using UnityEngine;

[CreateAssetMenu(menuName = "TD/TowerData")]
public class TowerData : ScriptableObject
{
    [Header("Behavior")]
    public bool isAuraTower = false;
    public AuraData auraData;

    public string towerName;
    public int towerPrice;
    public TowerType towerType;
    
    [Header("Prefab of the tower")]
    public GameObject towerPrefab;

    [Header("Levels 1-5")]
    public TowerLevelData[] levels = new TowerLevelData[5];

    [System.Serializable]
    public class BuffTowerLevelData
    {
        public float attackSpeedBonusPercent;
        public float range;
        public bool revealInvisible;
    }

    [Header("Buff Tower Levels")]
    public BuffTowerLevelData[] buffLevels = new BuffTowerLevelData[5];
}

public enum TowerType
{
    Ground,
    Water,
    Hill
}
