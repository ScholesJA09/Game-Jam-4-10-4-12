using UnityEngine;

public class ContactAttack : MonoBehaviour
{
    [Header("Attack")]
    [SerializeField] private int damage = 10;
    [SerializeField] private bool onlyDamagePlayer = true;

    [Header("Damage Cooldown")]
    [SerializeField] private bool useDamageCooldown = true;
    [SerializeField] private float damageCooldown = 0.5f;

    [HideInInspector] public bool disable = false;

    private float cooldownTimer = 0f;

    private void Awake()
    {
        if (damage <= 0)
        {
            Debug.LogWarning($"{gameObject.name}'s damage was too low. Defaulting to 1.", gameObject);
            damage = 1;
        }

        if (GetComponent<Collider2D>() == null)
        {
            Debug.LogError($"No Collider2D found on {gameObject.name}. Add one for this to deal damage.", gameObject);
            enabled = false;
        }
    }

    private void Update()
    {
        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryDamage(collision.gameObject);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryDamage(collision.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        TryDamage(collision.gameObject);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        TryDamage(collision.gameObject);
    }

    private void TryDamage(GameObject target)
    {
        if (disable)
            return;

        if (useDamageCooldown && cooldownTimer > 0f)
            return;

        if (onlyDamagePlayer)
        {
            PlayerHealth playerHealth = target.GetComponent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.ChangeHP(-damage);
                cooldownTimer = damageCooldown;
            }
        }
        else
        {
            PlayerHealth playerHealth = target.GetComponent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.ChangeHP(-damage);
                cooldownTimer = damageCooldown;
                return;
            }

            EnemyHealth enemyHealth = target.GetComponent<EnemyHealth>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
                cooldownTimer = damageCooldown;
            }
        }
    }
}