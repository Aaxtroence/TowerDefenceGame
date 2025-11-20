using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TowerHotbar : MonoBehaviour
{
    public static TowerHotbar Instance;

    [Header("UI Slots")]
    public List<TowerHotbarSlot> slots = new List<TowerHotbarSlot>();
    public List<TowerData> availableTowers;

    [Header("Cancel Button")]
    public Button cancelButton;

    private TowerData selectedTower;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        for (int i = 0; i < slots.Count; i++)
        {
            if (i < availableTowers.Count)
            {
                slots[i].Setup(availableTowers[i]);
                slots[i].OnSelected += OnSlotSelected;
            }
            else
            {
                slots[i].gameObject.SetActive(false);
            }
        }
        
        cancelButton.gameObject.SetActive(false);
        cancelButton.onClick.AddListener(OnCancelClicked);
    }


    private void OnDestroy()
    {
        foreach (var slot in slots)
        {
            if (slot != null) 
                slot.OnSelected -= OnSlotSelected;
        }

        cancelButton.onClick.RemoveListener(OnCancelClicked);
    }

    private void OnSlotSelected(TowerData towerData)
    {
        if (!PlayerMoney.Instance.Enough(towerData.towerPrice))
        {
            Debug.Log("Not enough money!");
            return;
        }

        selectedTower = towerData;

        TilePlacementManager.Instance.StartPlacementMode(towerData);

        ShowCancelButton();
    }

    private void OnCancelClicked()
    {
        TilePlacementManager.Instance.CancelPlacement();
    }

    public void ShowCancelButton()
    {
        cancelButton.gameObject.SetActive(true);
    }

    public void HideCancelButton()
    {
        cancelButton.gameObject.SetActive(false);
    }
}