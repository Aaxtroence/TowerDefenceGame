using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class AuraController : MonoBehaviour
{
    public AuraData auraData;
    private BaseTower owner;
    private readonly HashSet<IBuffable> buffed = new();

    private object source;

    public void Init(BaseTower ownerTower, AuraData data)
    {
        owner = ownerTower;
        auraData = data;
        source = this;

        var col = GetComponent<CircleCollider2D>();
        col.isTrigger = true;
        if (owner != null && owner.data != null)
        {
            col.radius = owner.Current.range;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<IBuffable>(out var buffable))
        {
            if (buffable != null && !buffed.Contains(buffable))
            {
                buffable.ApplyAura(auraData, source);
                buffed.Add(buffable);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent<IBuffable>(out var buffable))
        {
            if (buffable != null && buffed.Contains(buffable))
            {
                buffable.RemoveAura(auraData, source);
                buffed.Remove(buffable);
            }
        }
    }

    private void OnDisable()
    {
        foreach (var b in buffed)
            b.RemoveAura(auraData, source);
        buffed.Clear();
    }
}
