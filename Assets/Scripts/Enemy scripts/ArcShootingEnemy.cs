using UnityEngine;

public class ArcShootingEnemy : MonoBehaviour
{
    public Transform target; // Цель (игрок)
    public GameObject projectilePrefab; // Префаб снаряда
    public Transform firePoint; // Точка выстрела
    public float projectileSpeed = 10f; // Скорость снаряда
    public float firingAngle = 45f; // Угол выстрела (в градусах)
    public float firingRate = 2f; // Задержка между выстрелами (в секундах)
    public float detectionRange = 5f;
    public float shootCooldown = 2f;

    private float nextFireTime;
    private float lastShootTime = -Mathf.Infinity; // Чтобы можно было стрелять сразу

    void Update()
    {
        target = GameObject.FindGameObjectWithTag("Player").transform;

        // Проверяем расстояние до цели по оси X
        float distanceToTarget = Mathf.Abs(target.transform.position.x - transform.position.x);
        
        if (distanceToTarget <= detectionRange && Time.time - lastShootTime >= shootCooldown)
        {
            FireProjectile();
            lastShootTime = Time.time; // Запоминаем время последнего выстрела
            nextFireTime = Time.time + firingRate;
        }
      /*  if (Time.time >= nextFireTime && target != null)
        {
            FireProjectile();
            nextFireTime = Time.time + firingRate;
        }
        */
    }

    void FireProjectile()
    {
        // Создаем снаряд
        GameObject projectile = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        
        // Рассчитываем начальную скорость для дуги
        Vector3 direction = target.position - firePoint.position;
        float distance = direction.magnitude;
        
        // Вычисляем начальную скорость с учетом угла и гравитации
        float projectileVelocity = CalculateLaunchSpeed(distance, firingAngle);
        
        // Нормализуем направление (без вертикальной составляющей)
        direction.y = 0;
        direction.Normalize();
        
        // Добавляем вертикальную составляющую для дуги
        direction.y = Mathf.Tan(firingAngle * Mathf.Deg2Rad);
        
        // Применяем силу
        Rigidbody rb = projectile.GetComponent<Rigidbody>();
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
        if (firePoint && target)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(firePoint.position, target.position);
            
            // Предсказание траектории
            if (Application.isPlaying)
            {
                Vector3 direction = target.position - firePoint.position;
                float distance = direction.magnitude;
                float velocity = CalculateLaunchSpeed(distance, firingAngle);
                
                direction.y = 0;
                direction.Normalize();
                direction.y = Mathf.Tan(firingAngle * Mathf.Deg2Rad);
                
                Vector3 prevPos = firePoint.position;
                int steps = 20;
                for (int i = 1; i <= steps; i++)
                {
                    float time = (float)i / steps * 2f;
                    Vector3 newPos = firePoint.position + direction * velocity * time;
                    newPos.y += 0.5f * Physics.gravity.y * time * time;
                    Gizmos.DrawLine(prevPos, newPos);
                    prevPos = newPos;
                }
            }
        }
    }
}
