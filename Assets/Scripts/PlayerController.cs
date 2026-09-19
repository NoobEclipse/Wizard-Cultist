using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Shooting")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float baseFireRate = 0.2f;
    [SerializeField] private float rapidFireRate = 0.08f;
    [SerializeField] private float firePointDistance = 0.6f;
    [SerializeField] private float spreadAngle = 15f; // Angle for shotgun bullets

    private Rigidbody2D rb;
    private Animator animator;
    private Vector2 moveInput;
    private Vector2 fireInput;
    private float nextFireTime;

    // Power-up States
    private bool hasRapidFire;
    private float rapidFireTimer;
    private bool hasShotgun;
    private float shotgunTimer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    public void OnMove(InputValue value) => moveInput = value.Get<Vector2>();
    public void OnFire(InputValue value) => fireInput = value.Get<Vector2>();

    private void FixedUpdate()
    {
        rb.linearVelocity = moveInput * moveSpeed;
    }

    private void Update()
    {
        // Update walk animation parameter
        if (animator != null)
        {
            bool isMoving = moveInput.sqrMagnitude > 0.01f;
            animator.SetBool("IsMoving", isMoving);
        }

        HandlePowerUpTimers();

        if (fireInput != Vector2.zero && Time.time >= nextFireTime)
        {
            Vector2 fireDir = GetCardinalDirection(fireInput);
            UpdateFirePointPosition(fireDir);

            float currentRate = hasRapidFire ? rapidFireRate : baseFireRate;
            Shoot(fireDir);

            nextFireTime = Time.time + currentRate;
        }
    }

    private void HandlePowerUpTimers()
    {
        if (hasRapidFire)
        {
            rapidFireTimer -= Time.deltaTime;
            if (rapidFireTimer <= 0f) hasRapidFire = false;
        }

        if (hasShotgun)
        {
            shotgunTimer -= Time.deltaTime;
            if (shotgunTimer <= 0f) hasShotgun = false;
        }
    }

    public void ApplyPowerUp(PowerUpType type, float duration)
    {
        if (type == PowerUpType.RapidFire)
        {
            hasRapidFire = true;
            rapidFireTimer = duration;
        }
        else if (type == PowerUpType.Shotgun)
        {
            hasShotgun = true;
            shotgunTimer = duration;
        }
    }

    private Vector2 GetCardinalDirection(Vector2 input)
    {
        if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
            return new Vector2(Mathf.Sign(input.x), 0f);
        else if (Mathf.Abs(input.y) > 0f)
            return new Vector2(0f, Mathf.Sign(input.y));
        return Vector2.zero;
    }

    private void UpdateFirePointPosition(Vector2 direction)
    {
        if (firePoint != null)
            firePoint.localPosition = (Vector3)direction * firePointDistance;
    }

    private void Shoot(Vector2 direction)
    {
        if (projectilePrefab == null || direction == Vector2.zero) return;

        Vector3 spawnPosition = firePoint != null ? firePoint.position : transform.position;
        float baseAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        if (hasShotgun)
        {
            // Fire 3 spread projectiles (-15°, 0°, +15°)
            SpawnBullet(spawnPosition, baseAngle - spreadAngle);
            SpawnBullet(spawnPosition, baseAngle);
            SpawnBullet(spawnPosition, baseAngle + spreadAngle);
        }
        else
        {
            // Standard single projectile
            SpawnBullet(spawnPosition, baseAngle);
        }
    }

    private void SpawnBullet(Vector3 position, float angle)
    {
        Quaternion rotation = Quaternion.Euler(0, 0, angle);
        Instantiate(projectilePrefab, position, rotation);
    }
}