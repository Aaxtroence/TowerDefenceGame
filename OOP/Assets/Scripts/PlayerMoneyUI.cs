using UnityEngine;
using TMPro;
using DG.Tweening;

public class PlayerMoneyUI : MonoBehaviour
{
    public static PlayerMoneyUI Instance;

    [Header("UI Elements")]
    public TMP_Text moneyText;

    [Header("Animation Settings")]
    public float animationDuration = 2f;

    private int targetMoney;
    private float displayedMoney;
    private Tweener moneyTween;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (PlayerMoney.Instance != null)
        {
            targetMoney = PlayerMoney.Instance.money;
            displayedMoney = targetMoney;
            UpdateTextImmediate();
        }
    }

    private void UpdateText()
    {
        if (moneyText != null)
            moneyText.text = $"${Mathf.FloorToInt(displayedMoney)}";
    }

    private void UpdateTextImmediate()
    {
        if (moneyText != null)
            moneyText.text = $"${targetMoney}";
    }

    public void UpdateUI()
    {
        if (PlayerMoney.Instance == null) return;

        int newTarget = PlayerMoney.Instance.money;

        moneyTween?.Kill();

        moneyTween = DOTween.To(() => displayedMoney, x => 
        {
            displayedMoney = x;
            UpdateText();
        }, newTarget, animationDuration).SetEase(Ease.OutCubic);

        targetMoney = newTarget;
    }
}
