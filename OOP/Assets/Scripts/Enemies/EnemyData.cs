using UnityEngine;

[CreateAssetMenu(menuName = "TD/EnemyData")]
public class EnemyData : ScriptableObject
{
    public string enemyName;
    public GameObject enemyPrefab;
    public float hp = 10f;
    public float speed = 2f;
}
