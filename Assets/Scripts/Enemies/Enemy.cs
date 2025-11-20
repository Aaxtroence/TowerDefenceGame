using UnityEngine;

public class Enemy : MonoBehaviour, IHoverable
{
    private EnemyData data;

    private float hp;
    private float maxHp;
    private float speed;
    public bool isInvisible;

    private Path path;
    private int currentWaypointIndex = 0;

    private float distanceTravelled = 0f;
    private float totalPathLength = 0f;

    public float Progress { get; private set; }
    public bool IsDead => hp <= 0;

    public void Initialize(EnemyData enemyData, Path path)
    {
        this.data = enemyData;
        this.hp = enemyData.hp;
        this.maxHp = enemyData.hp;
        this.speed = enemyData.speed;

        SetPath(path);
    }

    private void Update()
    {
        if (IsDead || path == null || path.Length == 0) return;
        MoveAlongPath();
    }

    private void MoveAlongPath()
    {
        Vector3 target = path.GetPoint(currentWaypointIndex);
        Vector3 dir = (target - transform.position).normalized;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle + 90f);

        float step = speed * Time.deltaTime;
        float distToTarget = Vector3.Distance(transform.position, target);

        transform.position += dir * step;

        distanceTravelled += step;

        if (step >= distToTarget)
        {
            currentWaypointIndex++;

            if (currentWaypointIndex >= path.Length)
            {
                ReachEnd();
                return;
            }
        }

        Progress = Mathf.Clamp01(distanceTravelled / totalPathLength);
    }

    private void ReachEnd()
    {
        PlayerHealth.Instance.TakeDamage((int)hp);
        Destroy(gameObject);
    }

    public void TakeDamage(float amount)
    {
        hp -= amount;
        if (hp <= 0) Die();
    }

    private void Die()
    {
        Destroy(gameObject);
    }

    public void SetPath(Path path)
    {
        this.path = path;
        currentWaypointIndex = 0;
        distanceTravelled = 0f;

        totalPathLength = 0f;

        for (int i = 0; i < path.Length - 1; i++)
        {
            totalPathLength += Vector3.Distance(path.GetPoint(i), path.GetPoint(i + 1));
        }
    }

    public string GetName() => data.enemyName;
    public float GetHealth() => hp;
    public float GetMaxHealth() => maxHp;
}
