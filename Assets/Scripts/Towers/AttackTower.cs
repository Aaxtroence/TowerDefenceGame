using System.Collections.Generic;
using UnityEngine;

public class AttackTower : BaseTower
{
    private float cooldown;
    private Enemy currentTarget;

    private readonly HashSet<Enemy> enemiesInTrigger = new();

    private readonly List<Enemy> enemiesInRange = new();

    [HideInInspector] public float attackSpeedMultiplier = 1f;

    private bool levelCanSeeInvisible = false;
    private int seeInvisibleBuffs = 0;
    public bool canSeeInvisible => levelCanSeeInvisible || seeInvisibleBuffs > 0;

    private readonly List<float> activeBuffs = new();
    private Collider2D trigger;

    protected override void Awake()
    {
        base.Awake();
        trigger = GetComponent<Collider2D>();
        levelCanSeeInvisible = Current.seeInvisible;
    }

    private void Update()
    {
        cooldown -= Time.deltaTime;

        UpdateSeeInvisible();

        currentTarget = GetFarthestEnemy();
        if (currentTarget != null && cooldown <= 0f)
        {
            RotateToTarget(currentTarget.transform);
            Shoot(currentTarget);
            cooldown = 1f / (Current.fireRate * attackSpeedMultiplier);
        }
    }

    private void UpdateSeeInvisible()
    {
        bool prev = canSeeInvisible;
        levelCanSeeInvisible = Current.seeInvisible;

        if (prev != canSeeInvisible)
        {
            RefreshEnemiesInRange();
        }
    }

    private void RefreshEnemiesInRange()
    {
        enemiesInRange.Clear();

        foreach (var e in enemiesInTrigger)
        {
            if (e != null && !e.IsDead && (!e.isInvisible || canSeeInvisible))
            {
                enemiesInRange.Add(e);
            }
        }
    }

    private Enemy GetFarthestEnemy()
    {
        Enemy target = null;
        float maxProgress = float.MinValue;

        foreach (var e in enemiesInRange)
        {
            if (e == null || e.IsDead) continue;
            if (!canSeeInvisible && e.isInvisible) continue;

            if (e.Progress > maxProgress)
            {
                maxProgress = e.Progress;
                target = e;
            }
        }

        return target;
    }

    private void Shoot(Enemy enemy)
    {
        if (enemy == null) return;
        enemy.TakeDamage(Current.damage);
        PlayerMoney.Instance?.Add(Mathf.RoundToInt(Current.damage));
    }

    private void RotateToTarget(Transform t)
    {
        if (!towerSprite) return;
        Vector2 dir = t.position - transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f;
        towerSprite.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }


    public void AddEnemy(Enemy e)
    {
        if (e == null || e.IsDead) return;

        enemiesInTrigger.Add(e);

        if (!enemiesInRange.Contains(e) && (!e.isInvisible || canSeeInvisible))
            enemiesInRange.Add(e);
    }

    public void RemoveEnemy(Enemy e)
    {
        enemiesInTrigger.Remove(e);
        enemiesInRange.Remove(e);

        if (currentTarget == e)
            currentTarget = null;
    }


    public void ApplyBuff(float multiplier, bool revealInvisible = false)
    {
        if (!activeBuffs.Contains(multiplier))
            activeBuffs.Add(multiplier);

        if (revealInvisible)
        {
            int prev = seeInvisibleBuffs;
            seeInvisibleBuffs++;
            if (prev == 0)
                AddInvisibleEnemiesInTrigger();
        }

        UpdateMultiplier();
    }

    public void RemoveBuff(float multiplier, bool revealInvisible = false)
    {
        if (activeBuffs.Remove(multiplier))
            UpdateMultiplier();

        if (revealInvisible)
        {
            int prev = seeInvisibleBuffs;
            seeInvisibleBuffs = Mathf.Max(seeInvisibleBuffs - 1, 0);
            if (prev > 0 && seeInvisibleBuffs == 0)
                RefreshEnemiesInRange();
        }
    }

    private void AddInvisibleEnemiesInTrigger()
    {
        foreach (var e in enemiesInTrigger)
        {
            if (!enemiesInRange.Contains(e) && (!e.isInvisible || canSeeInvisible))
                enemiesInRange.Add(e);
        }
    }

    private void UpdateMultiplier()
    {
        attackSpeedMultiplier = 1f;
        if (activeBuffs.Count > 0)
            attackSpeedMultiplier = Mathf.Max(activeBuffs.ToArray());
    }
}
