using UnityEngine;
using UnityEngine.UI;

public class PlayerStats : MonoBehaviour
{
    public float damage = 10f;
    public float attackSpeed = 1f;
    public float maxHealth = 100f;
    public float currentHealth;
    public float critChance = 0f;
    public float critMultiplier = 1f;

    public void Heal(float amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
    }

    public float CalculateDamage()
    {
        if (Random.Range(0f, 100f) < critChance)
        {
            return damage * critMultiplier;
        }
        return damage;
    }
}

// Скрипт для кнопки улучшения
public class UpgradeButton : MonoBehaviour
{
    public Image iconImage;
    public Text nameText;
    public Text descriptionText;

    public void Initialize(Sprite icon, string name, string description, System.Action onClick)
    {
        iconImage.sprite = icon;
        nameText.text = name;
        descriptionText.text = description;
        
        GetComponent<Button>().onClick.AddListener(() => onClick?.Invoke());
    }
}
