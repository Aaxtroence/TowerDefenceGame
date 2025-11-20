using System.Collections.Generic;
using UnityEngine;

public class BuffTower : BaseTower
{
    private List<AttackTower> towersInRange = new();

    public float CurrentBonus => data.buffLevels[level].attackSpeedBonusPercent;
    public bool CanSeeInvisible => data.buffLevels[level].revealInvisible;

    public void AddTower(AttackTower t)
    {
        if (!towersInRange.Contains(t))
        {
            towersInRange.Add(t);
            ApplyBuff(t);
        }
    }

    public void RemoveTower(AttackTower t)
    {
        if (towersInRange.Remove(t))
            RemoveBuff(t);
    }

    private void ApplyBuffs()
    {
        foreach (var t in towersInRange)
            ApplyBuff(t);
    }

    private void RemoveBuffs()
    {
        foreach (var t in towersInRange)
            RemoveBuff(t);
    }

    private void ApplyBuff(AttackTower tower)
    {
        tower.ApplyBuff(1 + CurrentBonus / 100f, CanSeeInvisible);
    }

    private void RemoveBuff(AttackTower tower)
    {
        tower.RemoveBuff(1 + CurrentBonus / 100f, CanSeeInvisible);
    }

    public override bool Upgrade()
    {
        if (!base.Upgrade()) return false;

        var trigger = GetComponentInChildren<BuffRangeTrigger>();
        if (trigger != null)
            trigger.GetComponent<CircleCollider2D>().radius = data.buffLevels[level].range;

        RemoveBuffs();
        ApplyBuffs();
        return true;
    }

    private void OnEnable() => ApplyBuffs();
    private void OnDisable() => RemoveBuffs();
}
