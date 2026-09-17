using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Shooting")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 0.2f;
    [SerializeField] private float firePointDistance = 0.6f; // How far from player center the firePoint shifts

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Vector2 fireInput;
    private float nextFireTime;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnFire(InputValue value)
    {
        fireInput = value.Get<Vector2>();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = moveInput * moveSpeed;
    }

    private void Update()
    {
        if (fireInput != Vector2.zero && Time.time >= nextFireTime)
        {
            Vector2 fireDir = GetCardinalDirection(fireInput);

            // Dynamically position the FirePoint in the direction pressed
            UpdateFirePointPosition(fireDir);

            Shoot(fireDir);
            nextFireTime = Time.time + fireRate;
        }
    }

    private Vector2 GetCardinalDirection(Vector2 input)
    {
        if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
        {
            return new Vector2(Mathf.Sign(input.x), 0f);
        }
        else if (Mathf.Abs(input.y) > 0f)
        {
            return new Vector2(0f, Mathf.Sign(input.y));
        }
        return Vector2.zero;
    }

    private void UpdateFirePointPosition(Vector2 direction)
    {
        if (firePoint == null) return;

        // Moves the FirePoint local position in the cardinal direction (Up, Down, Left, Right)
        firePoint.localPosition = (Vector3)direction * firePointDistance;
    }

    private void Shoot(Vector2 direction)
    {
        if (projectilePrefab == null || direction == Vector2.zero) return;

        Vector3 spawnPosition = firePoint != null ? firePoint.position : transform.position;

        // Calculate rotation for projectile direction
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion rotation = Quaternion.Euler(0, 0, angle);

        Instantiate(projectilePrefab, spawnPosition, rotation);
    }
}