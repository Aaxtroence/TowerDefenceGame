using UnityEngine;

[CreateAssetMenu(menuName = "TD/AuraData")]
public class AuraData : ScriptableObject
{
    [Header("Описание баффа")]
    public float attackSpeedMultiplier = 1f;

    [Tooltip("Разрешить видеть невидимых врагов (true = включено)")]
    public bool revealInvisible = false;

    [Tooltip("Время действия баффа в секундах. 0 = пока в зоне.")]
    public float duration = 0f;
}
