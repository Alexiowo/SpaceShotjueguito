using UnityEngine;
public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 12f;
    void Start()
    {
        // Asignar velocidad hacia arriba al instanciarse
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.up * speed;
        // Auto-destruir después de 3 segundos (limpieza)
        Destroy(gameObject, 3f);
    }
}