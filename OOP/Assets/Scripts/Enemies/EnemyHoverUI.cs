using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class EnemyHoverUI : MonoBehaviour
{
    public static EnemyHoverUI Instance;

    public GameObject panel;
    public TMP_Text nameText;
    public Slider hpBar;

    private void Awake()
    {
        Instance = this;
        if (panel != null)
            panel.SetActive(false);
    }

    private void LateUpdate()
    {
        if (panel.activeSelf)
        {
            Vector3 mousePos = Input.mousePosition;
            panel.transform.position = mousePos + new Vector3(0, 15, 0);
        }
    }

    public void Show(IHoverable target)
    {
        if (panel == null || target == null) return;

        panel.SetActive(true);
        nameText.text = target.GetName();
        hpBar.maxValue = target.GetMaxHealth();
        hpBar.value = target.GetHealth();
    }

    public void Hide()
    {
        if (panel != null)
            panel.SetActive(false);
    }

    public void UpdateUI(IHoverable target)
    {
        if (panel.activeSelf && target != null)
        {
            hpBar.value = target.GetHealth();
        }
    }
}
