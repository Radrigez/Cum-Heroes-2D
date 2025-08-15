using UnityEngine;

public class Bullet : MonoBehaviour
{
     public int damage = 10;
     public int currentDamage;
     private float timerDestroy = 5;
     void Start()
     { 
         currentDamage = damage;
         Invoke("DestroyBullet", timerDestroy);
    }
    
    public void UpdateDamage()
    {
        damage += 10;
    }
     
    private void DestroyBullet() 
    { 
        Destroy(this.gameObject);
    }
}
