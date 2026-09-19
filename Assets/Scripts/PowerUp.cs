using UnityEngine;

public enum PowerUpType { RapidFire, Shotgun }

public class PowerUp : MonoBehaviour
{
    [SerializeField] private PowerUpType type;
    [SerializeField] private GameObject pickupBurstPrefab;
    [SerializeField] private float duration = 5f;
    [SerializeField] private float lifetime = 8f; // Despawns if not picked up

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                player.ApplyPowerUp(type, duration);
            }
            Destroy(gameObject);
        }

        if (pickupBurstPrefab != null)
        {
            Instantiate(pickupBurstPrefab, transform.position, Quaternion.identity);
        }
    }
}