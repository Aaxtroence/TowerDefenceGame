using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth Instance;

    public int health = 100;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void TakeDamage(int amount)
    {
        health -= amount;

        if (health < 0)
        {
            health = 0;
        }
        else if (health > 100)
        {
            health = 100;
        }
            
        PlayerHealthUI.Instance?.UpdateUI();

        if (health <= 0)
        {
            SceneManager.LoadScene("Defeat");
        }
    }

    public void Heal(int amount)
    {
        health += amount;

        PlayerHealthUI.Instance?.UpdateUI();
    }
}
