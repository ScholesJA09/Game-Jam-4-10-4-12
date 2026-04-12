using UnityEngine;

[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class EnemyProjectile : MonoBehaviour
{
    private Vector2 moveDirection;
    private float moveSpeed;
    private int damage;
    private float lifetime;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
    }

    public void SetValues(Vector2 direction, float speed, int damageAmount, float lifeTimeAmount)
    {
        moveDirection = direction.normalized;
        moveSpeed = speed;
        damage = damageAmount;
        lifetime = lifeTimeAmount;

        rb.linearVelocity = moveDirection * moveSpeed;

        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Projectile hit: " + collision.name);

        if (collision.gameObject.CompareTag("Wall")) 
        {
            Destroy(gameObject);
        }
        else if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.GetComponentInParent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.ChangeHP(-damage);
                Destroy(gameObject);
                return;
            }

            /*if (!collision.isTrigger)
            {
                Destroy(gameObject);
            }*/
        }
    }
}