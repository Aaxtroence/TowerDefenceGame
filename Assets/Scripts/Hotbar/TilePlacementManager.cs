using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class TilePlacementManager : MonoBehaviour
{
    public static TilePlacementManager Instance;

    [SerializeField] private Transform _towersParent;
    [Header("UI")]
    [SerializeField] private TMP_Text towersCountText;
    [SerializeField] private int maxTowers = 15;

    private TowerData towerToPlace;
    private GameObject previewTower;
    private SpriteRenderer previewSR;
    private GameObject rangePreview;
    private SpriteRenderer rangeSR;
    public Sprite _rangeSprite;

    [Header("Preview Settings")]
    public string previewSortingLayer = "UI";

    private HashSet<Vector3> occupiedTiles = new HashSet<Vector3>();
    private List<BaseTower> towersList = new List<BaseTower>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        UpdateTowersUI();
    }

    public void StartPlacementMode(TowerData towerData)
    {
        if (towerData == null || towersList.Count >= maxTowers) return;

        if (previewTower != null) Destroy(previewTower);

        BaseTower.HideAllRanges();
        ClickManager.Instance?.DeselectCurrentTowerPublic();

        towerToPlace = towerData;

        // Превью башни
        previewTower = new GameObject("TowerPreview");
        previewSR = previewTower.AddComponent<SpriteRenderer>();
        previewSR.sprite = towerData.levels[0].sprite;
        previewSR.sortingLayerName = previewSortingLayer;
        previewSR.sortingOrder = 4;
        previewSR.color = new Color(1f, 1f, 1f, 0.5f);
        previewTower.transform.localScale = new Vector3(0.4f, 0.4f, 1f);

        // Превью радиуса
        if (_rangeSprite != null)
        {
            rangePreview = new GameObject("RangePreview");
            rangePreview.transform.parent = previewTower.transform;
            rangeSR = rangePreview.AddComponent<SpriteRenderer>();
            rangeSR.sprite = _rangeSprite;
            rangeSR.sortingLayerName = previewSortingLayer;
            rangeSR.sortingOrder = 4;
            rangeSR.color = new Color(0f, 1f, 0f, 0.5f);
            float diameter = towerData.levels[0].range;
            rangePreview.transform.localScale = new Vector3(diameter, diameter, 1f);
            rangePreview.transform.localPosition = Vector3.zero;
        }
    }

    private void Update()
    {
        if (towerToPlace == null || previewTower == null) return;

        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;

        if (TryGetTileAtPosition(mousePos, out Vector3 tilePos))
        {
            previewTower.transform.position = tilePos;

            bool canPlace = !occupiedTiles.Contains(tilePos) && towersList.Count < maxTowers;
            previewSR.color = canPlace ? new Color(0f, 1f, 0f, 0.5f) : new Color(1f, 0f, 0f, 0.5f);

            if (rangeSR != null)
            {
                rangeSR.enabled = canPlace;
                rangeSR.color = new Color(0f, 1f, 0f, 0.75f);
            }

            if (Input.GetMouseButtonDown(0) && canPlace)
            {
                PlaceTower(tilePos);
            }
        }
        else
        {
            previewTower.transform.position = mousePos;
            previewSR.color = new Color(1f, 0f, 0f, 0.75f);

            if (rangeSR != null)
                rangeSR.enabled = false;
        }

        if (Input.GetMouseButtonDown(1))
            CancelPlacement();
    }

    private bool TryGetTileAtPosition(Vector3 pos, out Vector3 tilePos)
    {
        tilePos = Vector3.zero;
        RaycastHit2D hit = Physics2D.Raycast(pos, Vector2.zero);
        if (hit.collider == null) return false;

        string layerName = LayerMask.LayerToName(hit.collider.gameObject.layer);

        switch (towerToPlace.towerType)
        {
            case TowerType.Ground:
                if (layerName != "Grass") return false;
                break;
            case TowerType.Water:
                if (layerName != "Water") return false;
                break;
            case TowerType.Hill:
                if (layerName != "Hill") return false;
                break;
        }

        tilePos = hit.collider.bounds.center;
        return true;
    }

    private void PlaceTower(Vector3 position)
    {
        if (towerToPlace == null) return;
        
        if (!PlayerMoney.Instance.Spend(towerToPlace.towerPrice) || towersList.Count >= maxTowers)
        {
            CancelPlacement();
            return;
        }

        var towerObj = Instantiate(towerToPlace.towerPrefab, position, Quaternion.identity, _towersParent);
        towerObj.transform.localScale = new Vector3(0.4f, 0.4f, 1f);

        var tower = towerObj.GetComponent<BaseTower>();
        if (tower != null)
        {
            tower.data = towerToPlace;
            tower.tilePosition = position;
            towersList.Add(tower);
        }

        occupiedTiles.Add(position);
        UpdateTowersUI();

        Destroy(previewTower);
        towerToPlace = null;

        TowerHotbar.Instance?.HideCancelButton();
    }

    public void FreeTile(Vector3 tilePos, BaseTower tower = null)
    {
        occupiedTiles.Remove(tilePos);
        if (tower != null)
        {
            towersList.Remove(tower);
            UpdateTowersUI();
        }
    }


    public void CancelPlacement()
    {
        if (previewTower != null) Destroy(previewTower);
        previewTower = null;
        previewSR = null;

        if (rangePreview != null)
        {
            Destroy(rangePreview);
            rangePreview = null;
            rangeSR = null;
        }

        towerToPlace = null;

        TowerUI.Instance?.Hide();
        TowerHotbar.Instance?.HideCancelButton();
    }

    private void UpdateTowersUI()
    {
        if (towersCountText != null)
            towersCountText.text = $"Towers: {towersList.Count}/{maxTowers}";
    }

    public int GetCurrentTowerCount() => towersList.Count;
    public List<BaseTower> GetAllTowers() => towersList;
}
