using UnityEngine;
using TMPro;

public class PlayerHealthUI : MonoBehaviour
{
    public static PlayerHealthUI Instance;

    public TMP_Text healthText;

    public float updateSpeed = 400f;

    private int targetHealth;
    private float displayedHealth;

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
        targetHealth = PlayerHealth.Instance.health;
        displayedHealth = targetHealth;
        UpdateTextImmediate();
    }

    private void Update()
    {
        if (Mathf.Abs(displayedHealth - targetHealth) > 0.01f)
        {
            displayedHealth = Mathf.MoveTowards(displayedHealth, targetHealth, updateSpeed * Time.deltaTime);
            UpdateText();
        }
    }

    public void UpdateUI()
    {
        targetHealth = PlayerHealth.Instance.health;
    }

    private void UpdateText()
    {
        if (healthText != null)
            healthText.text = $"HP: {Mathf.FloorToInt(displayedHealth)}";
    }

    private void UpdateTextImmediate()
    {
        if (healthText != null)
            healthText.text = $"HP: {targetHealth}";
    }
}
