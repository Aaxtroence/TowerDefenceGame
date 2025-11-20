using UnityEngine;

public class PlayerMoney : MonoBehaviour
{
    public static PlayerMoney Instance;

    public int money = 1000;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public bool Enough(int amount)
    {
        return money >= amount;
    }

    public bool Spend(int amount)
    {
        if (money >= amount)
        {
            money -= amount;
            PlayerMoneyUI.Instance?.UpdateUI();
            return true;
        }
        return false;
    }

    public void Add(int amount)
    {
        money += amount;
        PlayerMoneyUI.Instance?.UpdateUI();
    }
}
