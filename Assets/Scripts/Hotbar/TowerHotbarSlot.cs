using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(Button))]
public class TowerHotbarSlot : MonoBehaviour
{
    [Header("UI")]
    public Image icon;
    public TMP_Text priceText;

    private Button button;
    private TowerData towerData;

    public TowerData TowerData => towerData;

    public delegate void OnSlotSelectedHandler(TowerData towerData);
    public event OnSlotSelectedHandler OnSelected;

    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnClick);
    }

    public void Setup(TowerData data)
    {
        towerData = data;
        if (icon != null) icon.sprite = data.levels[0].sprite;
        if (priceText != null) priceText.text = $"${data.towerPrice}";
    }

    private void OnClick()
    {
        OnSelected?.Invoke(towerData);
    }
}
