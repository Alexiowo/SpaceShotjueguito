using UnityEngine;
public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float moveSpeed = 7f;
    [Header("Disparo")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 0.3f;
    [SerializeField] private GameObject shieldVisual;

    private float nextFireTime = 0f;
    private float xMin, xMax, yMin, yMax;
    private float padding = 0.5f;
    void Start()
    {
        Camera cam = Camera.main;
        xMin = cam.ViewportToWorldPoint(Vector3.zero).x + padding;
        xMax = cam.ViewportToWorldPoint(Vector3.one).x - padding;
        yMin = cam.ViewportToWorldPoint(Vector3.zero).y + padding;
        yMax = cam.ViewportToWorldPoint(Vector3.one).y - padding;
    }
    void Update()
    {
        Move();
        Shoot();
    }
    void Move()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 movement = new Vector3(h, v, 0f) * moveSpeed * Time.deltaTime;
        transform.position += movement;
        float clampedX = Mathf.Clamp(transform.position.x, xMin, xMax);
        float clampedY = Mathf.Clamp(transform.position.y, yMin, yMax);
        transform.position = new Vector3(clampedX, clampedY, 0f);
    }
    void Shoot()
    {
        // Disparar al presionar Espacio, respetando el fireRate
        if (Input.GetKey(KeyCode.Space) && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;

            if (GameManager.Instance.IsDoubleShot())
            {
                Instantiate(bulletPrefab, firePoint.position + Vector3.left * 0.3f, Quaternion.identity);
                Instantiate(bulletPrefab, firePoint.position + Vector3.right * 0.3f, Quaternion.identity);
            }
            else
            {
                Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
            }
        }
    }
    public void ToggleShield(bool state)
    {
        if (shieldVisual != null)
            shieldVisual.SetActive(state);
    }
}