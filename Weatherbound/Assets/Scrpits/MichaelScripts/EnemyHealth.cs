using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    [System.Serializable]
    public class SimpleDrop
    {
        public GameObject prefab;
        [Tooltip("Higher = more likely to be chosen")]
        public float weight = 1f;
    }

    [Header("Health")]
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private int currentHealth;

    [Header("Settings")]
    [SerializeField] private bool immortal = false;
    [SerializeField] private bool dead = false;
    [SerializeField] private bool useInvulnerability = true;
    [SerializeField] private float invulnerabilityTime = 0.2f;
    private bool isImmune = false;

    [Header("Health Bar")]
    [SerializeField] private bool healthBar = false;
    [SerializeField] private Image healthBarFill;

    [Header("Death")]
    [SerializeField] private float timeToDie = 0f;
    [SerializeField] private bool disableCollidersOnDeath = true;
    [SerializeField] private bool stopMovementOnDeath = true;
    [SerializeField] private bool destroyOnDeath = true;

    [Header("Drops")]
    [SerializeField] private bool dropThings = false;
    [SerializeField] private List<SimpleDrop> possibleDrops = new List<SimpleDrop>();

    [Header("XP")]
    [SerializeField] private bool giveXPOnDeath = false;
    [SerializeField] private int xpValue = 1;

    [Header("Events")]
    [SerializeField] private UnityEvent onDamageTaken;
    [SerializeField] private UnityEvent onDeath;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsDead => dead;

    public AudioClip hurtSound;
    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        currentHealth = maxHealth;
        UpdateHealthBar();
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0)
        {
            Debug.LogWarning($"{name}: Tried to take damage less than or equal to 0.");
            return;
        }

        if (immortal || dead || isImmune)
            return;

        currentHealth -= amount;

        if (currentHealth < 0)
            currentHealth = 0;

        UpdateHealthBar();
        onDamageTaken?.Invoke();

        if (hurtSound != null)
        {
            audioSource.clip = hurtSound;
            audioSource.Play();
        }

        if (currentHealth <= 0)
        {
            Die();
        }
        else if (useInvulnerability)
        {
            isImmune = true;
            Invoke(nameof(ResetImmunity), invulnerabilityTime);
        }
    }

    public void FillHealth(int amount)
    {
        if (immortal || dead)
            return;

        if (amount <= 0)
        {
            Debug.LogWarning($"{name}: Heal amount must be greater than 0.");
            return;
        }

        currentHealth += amount;

        if (currentHealth > maxHealth)
            currentHealth = maxHealth;

        UpdateHealthBar();
    }

    private void Die()
    {
        if (dead)
            return;

        dead = true;
        onDeath?.Invoke();

        Animator animator = GetComponent<Animator>();
        if (animator != null)
        {
            animator.SetBool("Death", true);
        }

        if (stopMovementOnDeath)
        {
            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.angularVelocity = 0f;
            }

            EnemyChase chase = GetComponent<EnemyChase>();
            if (chase != null)
            {
                chase.enabled = false;
            }

            ContactAttack contactAttack = GetComponent<ContactAttack>();
            if (contactAttack != null)
            {
                contactAttack.disable = true;
            }

            EnemyShooter shooter = GetComponent<EnemyShooter>();
            if (shooter != null)
            {
                shooter.enabled = false;
            }
        }

        if (disableCollidersOnDeath)
        {
            Collider2D[] colliders = GetComponents<Collider2D>();
            foreach (Collider2D c in colliders)
            {
                c.enabled = false;
            }
        }

        if (dropThings)
        {
            DropRewards();
        }

        if (giveXPOnDeath)
        {
            Debug.Log($"{name} died and should give {xpValue} XP.");
        }

        if (destroyOnDeath)
        {
            Invoke(nameof(WhenDead), timeToDie);
        }
    }

    private void DropRewards()
    {
        if (possibleDrops == null || possibleDrops.Count == 0)
        {
            Debug.LogWarning($"{name}: No drops assigned.");
            return;
        }

        float totalWeight = 0f;

        foreach (var drop in possibleDrops)
        {
            if (drop != null && drop.prefab != null)
            {
                totalWeight += drop.weight;
            }
        }

        if (totalWeight <= 0f)
        {
            Debug.LogWarning($"{name}: All drop weights are zero.");
            return;
        }

        float randomValue = Random.Range(0f, totalWeight);
        float currentWeight = 0f;

        foreach (var drop in possibleDrops)
        {
            if (drop == null || drop.prefab == null)
                continue;

            currentWeight += drop.weight;

            if (randomValue <= currentWeight)
            {
                Instantiate(drop.prefab, transform.position, Quaternion.identity);
                return;
            }
        }
    }

    public void WhenDead()
    {
        Destroy(gameObject);
    }

    private void ResetImmunity()
    {
        isImmune = false;
    }

    private void UpdateHealthBar()
    {
        if (healthBar && healthBarFill != null)
        {
            healthBarFill.fillAmount = (float)currentHealth / maxHealth;
        }
    }
}