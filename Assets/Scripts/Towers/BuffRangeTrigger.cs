using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class BuffRangeTrigger : MonoBehaviour
{
    private BuffTower buffTower;

    private void Awake()
    {
        buffTower = GetComponentInParent<BuffTower>();
        if (buffTower == null)
            Debug.LogError("BuffTower not found on parent!");
        
        var col = GetComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = buffTower.Current.range;
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.TryGetComponent<AttackTower>(out var atk))
        {
            buffTower.AddTower(atk);
        }
    }

    private void OnTriggerExit2D(Collider2D col)
    {
        if (col.TryGetComponent<AttackTower>(out var atk))
        {
            buffTower.RemoveTower(atk);
        }
    }
}
