using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 15f;
    [SerializeField] private float lifetime = 3f;

    private void Start()
    {
        // Automatically destroy bullet after set time to clean up scene
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        // Move forward along the direction the bullet is facing
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Ignore collision with the player
        if (other.CompareTag("Player")) return;

        // Destroy bullet on hit with anything else
        Destroy(gameObject);
    }
}