using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Text;

public class TowerUI : MonoBehaviour
{
    public static TowerUI Instance;

    [Header("UI Panel")]
    public GameObject panel;

    [Header("Tower Name & Stats")]
    public TMP_Text nameText;
    public TMP_Text statsText; // Один текстовый объект для всех показателей

    [Header("Buttons")]
    public Button upgradeButton;
    public TMP_Text upgradeButtonText;
    public Button sellButton;
    public TMP_Text sellButtonText;

    private BaseTower selectedTower;

    private void Awake()
    {
        if (Instance != null)
            Destroy(gameObject);
        else
            Instance = this;

        if (panel != null)
            panel.SetActive(false);
    }

    public void Show(BaseTower tower)
    {
        if (panel == null || tower == null) return;
        selectedTower = tower;
        panel.SetActive(true);
        UpdateUI(tower);

        // Кнопки
        upgradeButton.onClick.RemoveAllListeners();
        upgradeButton.onClick.AddListener(() =>
        {
            if (tower.Upgrade())
                UpdateUI(tower);
        });

        sellButton.onClick.RemoveAllListeners();
        sellButton.onClick.AddListener(() => tower.Sell());
    }

    public void Hide()
    {
        panel.SetActive(false);
        selectedTower = null;
    }

    public void UpdateUI(BaseTower tower)
    {
        if (tower == null || tower.data == null) return;

        nameText.text = $"{tower.data.towerName}  LVL: {tower.level + 1}";

        StringBuilder sb = new StringBuilder();
        TowerLevelData current = tower.Current;
        TowerLevelData next = tower.level < tower.data.levels.Length - 1 ? tower.data.levels[tower.level + 1] : null;

        // Стандартные статы
        if (current.damage != 0)
            sb.AppendLine(next != null && current.damage != next.damage ? 
                $"Damage: {current.damage} > {next.damage}" : 
                $"Damage: {current.damage}");

        if (current.range != 0)
            sb.AppendLine(next != null && current.range != next.range ? 
                $"Range: {current.range} > {next.range}" : 
                $"Range: {current.range}");

        if (current.fireRate != 0)
            sb.AppendLine(next != null && current.fireRate != next.fireRate ? 
                $"Fire Rate: {current.fireRate} > {next.fireRate}" : 
                $"Fire Rate: {current.fireRate}");

        // Видимость невидимых для обычной башни
        if (current.seeInvisible)
            sb.AppendLine("Can See Invisible");
        else if (next != null && next.seeInvisible)
            sb.AppendLine("Will see invisible");

        // Баффы для BuffTower
        if (tower is BuffTower buffTower)
        {
            float currentBonus = buffTower.CurrentBonus;
            float nextBonus = 0f;
            if (buffTower.level < buffTower.data.buffLevels.Length - 1)
                nextBonus = buffTower.data.buffLevels[buffTower.level + 1].attackSpeedBonusPercent;

            if (currentBonus != 0)
                sb.AppendLine(nextBonus != 0 && currentBonus != nextBonus ?
                    $"Attack Speed Buff: x{1 + currentBonus/100f:F2} ({currentBonus}%) > x{1 + nextBonus/100f:F2} ({nextBonus}%)" :
                    $"Attack Speed Buff: x{1 + currentBonus/100f:F2} ({currentBonus}%)");

            bool currentSeeInvisible = buffTower.data.buffLevels[buffTower.level].revealInvisible;
            bool nextSeeInvisible = buffTower.level < buffTower.data.buffLevels.Length - 1 &&
                                    buffTower.data.buffLevels[buffTower.level + 1].revealInvisible;

            if (currentSeeInvisible)
                sb.AppendLine("Can See Invisible");
            else if (nextSeeInvisible)
                sb.AppendLine("Will see invisible");
        }

        // Активные баффы для AttackTower
        if (tower is AttackTower atkTower)
        {
            if (atkTower.attackSpeedMultiplier > 1f)
            {
                float bonusPercent = (atkTower.attackSpeedMultiplier - 1f) * 100f;
                sb.AppendLine($"Active Buff: x{atkTower.attackSpeedMultiplier - 1f:F2} ({bonusPercent:F0}%)");
            }

            // Добавляем текст про видимость от баффа только если башня сама по уровню НЕ видит невидимых
            if (!atkTower.Current.seeInvisible && atkTower.canSeeInvisible)
                sb.AppendLine("Can See Invisible (from Buff)");
        }

        statsText.text = sb.ToString();

        // Кнопки апгрейда
        if (tower.level < tower.data.levels.Length - 1)
        {
            upgradeButtonText.text = $"Upgrade: ${current.upgradeCost}";
            upgradeButton.interactable = true;
        }
        else
        {
            upgradeButtonText.text = "MAX LEVEL";
            upgradeButton.interactable = false;
        }

        // Продажа
        sellButtonText.text = $"Sell: ${current.sellCost}";
    }
}
