using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public enum PowerType { DoubleShot, Shield }

    [SerializeField] private PowerType type;
    [SerializeField] private float speed = 2f;

    void Start()
    {
        Destroy(gameObject, 6f);
    }

    void Update()
    {
        transform.Translate(Vector2.down * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (type == PowerType.DoubleShot)
                GameManager.Instance.ActivateDoubleShot();

            if (type == PowerType.Shield)
                GameManager.Instance.ActivateShield();

            Destroy(gameObject);
        }
    }
}