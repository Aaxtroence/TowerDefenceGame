using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    public static EnemySpawner Instance;
    [SerializeField] private Transform _enemiesParent;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void SpawnEnemy(EnemyData data, Path path)
    {
        GameObject enemyObj = Instantiate(data.enemyPrefab, path.GetPoint(0), Quaternion.identity, _enemiesParent);
        Enemy enemy = enemyObj.GetComponent<Enemy>();
        if (enemy != null)
        {
            enemy.Initialize(data, path);
        }
    }
}
