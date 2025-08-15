using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    public static PlayerShoot instance { get; private set; }
    
    public float speedPlayer = 2;
    private Vector3 playerPos = new Vector3();
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float bulletSpeed;
    [SerializeField] private float bulletLifeTime;
    [SerializeField] private float bulletDamage;
    [SerializeField] private Transform bulletPos;
    private Rigidbody2D rb;
    private Vector2 inputVector;
    public Joystick joystick;
    public Transform[] pointPosition = new Transform[5];
    
    

    private void Awake()
    {
        instance = this;
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        inputVector = inputVector.normalized;
        rb.MovePosition(rb.position + inputVector * (speedPlayer * Time.deltaTime));
     
    }
    void Update()
    {
        inputVector = GameInput.Instance.GetMovementVector();
        Shoot();
        
        MovePlayer();
       
    }
    
    public void MovePlayer()
    {
        float horizontal = joystick.Horizontal;
        if (inputVector != null)
        {
            Vector3 movement = new Vector3(horizontal, 0f, 0f);
            transform.Translate(movement * speedPlayer * Time.deltaTime);
        }
    }
    public void MovePlayerEnd()
    {
        speedPlayer = 0;
        float horizontal = Input.GetAxis("Horizontal") + 1;
        Vector3 movement = new Vector3(horizontal, 0f, 0f);
        transform.Translate(movement * speedPlayer * Time.deltaTime);
        
    }

   public void UpSpeedArrow()
   {
       bulletSpeed += 500;
   }
    public void Shoot()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mausePos = Input.mousePosition;
            Vector2 miusePoint = Camera.main.ScreenToWorldPoint( new Vector2(mausePos.x, mausePos.y));
            GameObject bullet = Instantiate(bulletPrefab, bulletPos.transform.position, Quaternion.identity);
            Vector3 direction = (miusePoint - rb.position).normalized;
            bullet.GetComponent<Rigidbody2D>().AddForce(direction * bulletSpeed );
            Debug.Log("Shot");
        }
    }
    
    public Vector3 GetPlayerScreenPosition()
    {
        Vector3 vectorPlayerPosition = Camera.main.WorldToScreenPoint(transform.position);
        return vectorPlayerPosition;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("ArrowEnemy"))
        {
            GetComponent<HPSystem>().TakeDamage(10);
            GetComponent<HpBar>().TakeDamage(10);
        }
    }
}
