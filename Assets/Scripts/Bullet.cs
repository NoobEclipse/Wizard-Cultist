using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 15f;
    [SerializeField] private float lifetime = 3f;

    private void Start()
    {
        // Safety cleanup after set lifetime
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Ignore collisions with Player or other Bullets
        if (other.CompareTag("Player") || other.gameObject.layer == LayerMask.NameToLayer("Bullet"))
        {
            return;
        }

        // Destroy bullet if it hits an Obstacle/Wall
        if (other.gameObject.layer == LayerMask.NameToLayer("Obstacles") || other.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }
}