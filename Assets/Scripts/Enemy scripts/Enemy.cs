using UnityEngine;

public class Enemy : MonoBehaviour
{
    public Transform target;
    public float speed;
    public GameObject bulletPrefab;
    public Transform bulletPos;
    private float bulletSpeed = 10;
    public float detectionRange = 5f;
    public float shootCooldown = 2f;
    public GameObject projectilePrefab; // Префаб снаряда
    public Transform firePoint; // Точка выстрела
    public float projectileSpeed = 10f; // Скорость снаряда
    public float firingAngle = 45f; // Угол выстрела (в градусах)
    public float firingRate = 2f; // Задержка между выстрелами (в секундах)
    private Rigidbody2D rb;
    public int defoldDamage;
    private float lastShootTime = -Mathf.Infinity; // Чтобы можно было стрелять сразу

    void Start()
    {
    }

    void Update()
    {
        target = GameObject.FindGameObjectWithTag("Player").transform;

        // Проверяем расстояние до цели по оси X
        float distanceToTarget = Mathf.Abs(target.transform.position.x - transform.position.x);
        
        Debug.Log(distanceToTarget);
        
        // Если цель в пределах дистанции и прошло достаточно времени с последнего выстрела
        if (distanceToTarget <= detectionRange && Time.time - lastShootTime >= shootCooldown)
        {
            FireProjectile();
            lastShootTime = Time.time; // Запоминаем время последнего выстрела
        }
    }
    
    public void Shoot()
    {
            GameObject bullet = Instantiate(bulletPrefab, bulletPos.transform.position, Quaternion.identity);
            Vector2 direction = (target.transform.position - bulletPos.position).normalized;
            bullet.GetComponent<Rigidbody2D>().AddForce(direction * bulletSpeed , ForceMode2D.Impulse);
            Debug.Log("Shot");
    }
      void FireProjectile()
    {
        // Создаем снаряд
        GameObject projectile = Instantiate(bulletPrefab, bulletPos.position, Quaternion.identity);
        
        // Рассчитываем начальную скорость для дуги
        Vector3 direction = target.position - bulletPos.position;
        float distance = direction.magnitude;
        
        // Вычисляем начальную скорость с учетом угла и гравитации
        float projectileVelocity = CalculateLaunchSpeed(distance, firingAngle);
        
        // Нормализуем направление (без вертикальной составляющей)
        direction.y = 0;
        direction.Normalize();
        
        // Добавляем вертикальную составляющую для дуги
        direction.y = Mathf.Tan(firingAngle * Mathf.Deg2Rad);
        
        // Применяем силу
        Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();
        rb.linearVelocity = direction * projectileVelocity;
        
        Debug.Log("Выстрел по дуге!");
    }

    float CalculateLaunchSpeed(float distance, float angle)
    {
        // Физическая формула для расчета начальной скорости
        float gravity = Physics.gravity.magnitude;
        float angleInRadians = angle * Mathf.Deg2Rad;
        
        // V = √(g * d / sin(2θ))
        float speed = Mathf.Sqrt((gravity * distance) / Mathf.Sin(2 * angleInRadians));
        
        return speed;
    }

    // Визуализация в редакторе
    void OnDrawGizmosSelected()
    {
        if (bulletPos && target)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(bulletPos.position, target.position);
            
            // Предсказание траектории
            if (Application.isPlaying)
            {
                Vector3 direction = target.position - bulletPos.position;
                float distance = direction.magnitude;
                float velocity = CalculateLaunchSpeed(distance, firingAngle);
                
                direction.y = 0;
                direction.Normalize();
                direction.y = Mathf.Tan(firingAngle * Mathf.Deg2Rad);
                
                Vector3 prevPos = bulletPos.position;
                int steps = 20;
                for (int i = 1; i <= steps; i++)
                {
                    float time = (float)i / steps * 2f;
                    Vector3 newPos = bulletPos.position + direction * velocity * time;
                    newPos.y += 0.5f * Physics.gravity.y * time * time;
                    Gizmos.DrawLine(prevPos, newPos);
                    prevPos = newPos;
                }
            }
        }
    }
    public int UpDamage(int damage)
    {
        defoldDamage = damage;
        damage += 10;
        return damage;
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("ArrowPlayer"))
        {
            HPSystem hpSystem = GetComponent<HPSystem>();
            HpBar hpBar = GetComponent<HpBar>();
            Bullet bullet = collision.gameObject.GetComponent<Bullet>();
        
            // Проверяем наличие компонентов
            if (bullet != null && hpSystem != null && hpBar != null)
            {
                // Применяем урон
                hpSystem.TakeDamage(bullet.damage);
                hpBar.TakeDamage(bullet.damage);
                
            
                // Уничтожаем стрелу
                Destroy(collision.gameObject);
            
                Debug.Log($"Получен урон: {bullet.damage}, текущий HP: {hpSystem.currentHP}");
            }
            else
            {
                Debug.LogWarning("Не найден необходимый компонент!", this);
            }
        }
    }
}
