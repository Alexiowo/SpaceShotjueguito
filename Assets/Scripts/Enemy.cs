using UnityEngine;
public class Enemy : MonoBehaviour
{
    [SerializeField] private float speed = 3f;
    [SerializeField] private int scoreValue = 100;
    [SerializeField] private GameObject[] powerUps;
    void Start()
    {
        // Movimiento constante hacia abajo
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.down * speed;
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Enemy tocó: " + other.tag);

        if (other.CompareTag("Bullet"))
        {
            GameManager.Instance.AddScore(scoreValue);

            // TEMP para probar
            Debug.Log("MUERE ENEMY");

            Destroy(other.gameObject);
            Destroy(gameObject);
        }
        else if (other.CompareTag("Player"))
        {
            Debug.Log("TOCÓ PLAYER");
            GameManager.Instance.PlayerHit();
            Destroy(gameObject);
        }
    }
    // Destruir si sale de la pantalla (por abajo)
    void OnBecameInvisible()
    {
        if (Random.value < 0.3f)
        {
            int index = Random.Range(0, powerUps.Length);
            Instantiate(powerUps[index], transform.position, Quaternion.identity);
        }
        Destroy(gameObject);
    }
}