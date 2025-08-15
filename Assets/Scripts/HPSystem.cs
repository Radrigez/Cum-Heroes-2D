using UnityEngine;

public class HPSystem : MonoBehaviour
{
    public static HPSystem instance {get; private set;}
    public float maxHP = 100;
    public float currentHP;
    
    void Start()
    {
        currentHP = maxHP;
       // UpdateHpBar();
    }
    public void TakeDamage(float damage)
    {
        currentHP -= damage;
        if (currentHP <= 0)
        {
            Die();
        }
        //UpdateHpBar();
    }
    public void UpdateHpBar()
    {
        currentHP = 100;
    }
    public void Die()
    {
        CoinManager cm = GameObject.FindObjectOfType<CoinManager>();
        cm.AddCoin();
        Destroy(this.gameObject);
    }
}
