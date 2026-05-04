using UnityEngine;

public class Enemy2 : MonoBehaviour
{
    [SerializeField] private float fallSpeed = 2.5f;
    [SerializeField] private float waveAmplitude = 2f;
    [SerializeField] private float waveFrequency = 3f;
    [SerializeField] private int hitPoints = 1;
    [SerializeField] private int scoreValue = 250;

    private float startX;
    private float time;

    void Start()
    {
        startX = transform.position.x;
    }

    void Update()
    {
        time += Time.deltaTime;

        float x = startX + Mathf.Sin(time * waveFrequency) * waveAmplitude;
        float y = transform.position.y - fallSpeed * Time.deltaTime;

        transform.position = new Vector3(x, y, 0f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            hitPoints--;

            Destroy(other.gameObject);

            if (hitPoints <= 0)
            {
                GameManager.Instance.AddScore(scoreValue);
                Destroy(gameObject);
            }
        }
        else if (other.CompareTag("Player"))
        {
            GameManager.Instance.PlayerHit();
            Destroy(gameObject);
        }
    }

    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}