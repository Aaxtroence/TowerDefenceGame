using UnityEngine;
using UnityEngine.EventSystems;

public class ClickManager : MonoBehaviour
{
    public static ClickManager Instance;
    public LayerMask towerLayer;

    private BaseTower currentSelectedTower;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Update()
    {
        if (!Input.GetMouseButtonDown(0)) return;

        if (EventSystem.current.IsPointerOverGameObject()) return;

        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 mousePos2D = new Vector2(mousePos.x, mousePos.y);

        RaycastHit2D hit = Physics2D.Raycast(mousePos2D, Vector2.zero, 10f, towerLayer);

        if (hit.collider == null)
        {
            DeselectCurrentTower();
            return;
        }

        BaseTower clickedTower = hit.collider.GetComponent<BaseTower>();

        if (clickedTower == null)
        {
            DeselectCurrentTower();
            return;
        }

        DeselectCurrentTower();
        currentSelectedTower = clickedTower;
        currentSelectedTower.OnSelect();
    }

    public void DeselectCurrentTowerPublic()
    {
        DeselectCurrentTower();
    }

    private void DeselectCurrentTower()
    {
        if (currentSelectedTower != null)
        {
            currentSelectedTower.OnDeselect();
            currentSelectedTower = null;
        }

        TowerUI.Instance?.Hide();
    }
}
