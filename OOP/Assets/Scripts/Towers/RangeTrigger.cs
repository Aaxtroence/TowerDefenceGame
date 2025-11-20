using UnityEngine;

public class RangeTrigger : MonoBehaviour
{
    private BaseTower tower;

    public void Init(BaseTower tower)
    {
        this.tower = tower;
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        switch (tower)
        {
            case AttackTower atk:
                if (col.TryGetComponent(out Enemy e)) atk.AddEnemy(e);
                break;
            case BuffTower buff:
                if (col.TryGetComponent(out AttackTower t)) buff.AddTower(t);
                break;
        }
    }

    private void OnTriggerExit2D(Collider2D col)
    {
        switch (tower)
        {
            case AttackTower atk:
                if (col.TryGetComponent(out Enemy e)) atk.RemoveEnemy(e);
                break;
            case BuffTower buff:
                if (col.TryGetComponent(out AttackTower t)) buff.RemoveTower(t);
                break;
        }
    }
}
