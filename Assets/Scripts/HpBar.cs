using UnityEngine;

public class HpBar : MonoBehaviour
{
    public float maxHealth = 100; 
    public Transform hpBarTransform;
    private float currentHealth; 
    public Vector3 initialScale;
    public float percent;
    public float percentUp;
    void Start() 
    {
        currentHealth = maxHealth; 
        initialScale = hpBarTransform.localScale;
    }
    
    public void TakeDamage(float damage) 
    { 
        currentHealth = Mathf.Max(0, currentHealth - damage); 
        UpdateHealthBar();
        
    }

    public void UpdateHpBar()
    {
        currentHealth = 100;
        UpdateHealthBar();
    }

    void UpdateHealthBar()
    {
        percent = currentHealth / maxHealth; 
        hpBarTransform.localScale = new Vector3(initialScale.x * percent, initialScale.y, initialScale.z);
    }
}
