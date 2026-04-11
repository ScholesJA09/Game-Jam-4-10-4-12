using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemyChase enemyChase;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private Transform player;

    [Header("Shooting")]
    [SerializeField] private float shootRange = 7f;
    [SerializeField] private float shootCooldown = 1.5f;
    [SerializeField] private float projectileSpeed = 6f;
    [SerializeField] private int damage = 10;
    [SerializeField] private float projectileLifetime = 4f;

    private float shootTimer = 0f;

    private void Start()
    {
        if (enemyChase == null)
        {
            enemyChase = GetComponent<EnemyChase>();
        }

        if (player == null)
        {
            GameObject foundPlayer = GameObject.FindWithTag("Player");
            if (foundPlayer != null)
            {
                player = foundPlayer.transform;
            }
        }

        if (firePoint == null)
        {
            firePoint = transform;
        }
    }

    private void Update()
    {
        if (projectilePrefab == null || player == null)
            return;

        if (shootTimer > 0f)
        {
            shootTimer -= Time.deltaTime;
        }

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer > shootRange)
            return;

        if (shootTimer <= 0f)
        {
            Shoot();
            shootTimer = shootCooldown;
        }
    }

    private void Shoot()
    {
        Vector2 shootDirection = GetFacingDirection();

        GameObject projectile = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);

        EnemyProjectile enemyProjectile = projectile.GetComponent<EnemyProjectile>();
        if (enemyProjectile != null)
        {
            enemyProjectile.SetValues(shootDirection, projectileSpeed, damage, projectileLifetime);
        }

        float angle = GetRotationFromDirection(shootDirection);
        projectile.transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private Vector2 GetFacingDirection()
    {
        if (enemyChase == null)
            return Vector2.down;

        switch (enemyChase.CurrentFacing)
        {
            case 0: return Vector2.up;
            case 1: return Vector2.left;
            case 2: return Vector2.down;
            case 3: return Vector2.right;
            default: return Vector2.down;
        }
    }

    private float GetRotationFromDirection(Vector2 direction)
    {
        if (direction == Vector2.up) return 0f;
        if (direction == Vector2.left) return 90f;
        if (direction == Vector2.down) return 180f;
        if (direction == Vector2.right) return 270f;

        return 0f;
    }
}