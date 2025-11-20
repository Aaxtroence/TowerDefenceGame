using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Wave
{
    public List<EnemyData> enemies = new List<EnemyData>();
    public float spawnInterval = 2f;                     
    public int prize;
}
