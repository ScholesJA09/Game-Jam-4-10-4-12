using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyChase : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform player;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2.5f;
    [SerializeField] private float chaseRange = 6f;
    [SerializeField] private float stopDistance = 0.75f;

    [Header("Facing")]
    [SerializeField] private float axisSwitchThreshold = 0.2f;

    [Header("Idle Facing")]
    [SerializeField] private bool useIdleDirectionChanges = true;
    [SerializeField] private float idleDirectionChangeInterval = 1.5f;

    [Header("Freeze")]
    [SerializeField] private bool isFrozen = false;
    private float frozenTimer = 0f;

    private Rigidbody2D rb;

    // 0 = up, 1 = left, 2 = down, 3 = right
    private int currentFacing = 2;
    private float idleTimer = 0f;

    public int CurrentFacing => currentFacing;
    public bool IsFrozen => isFrozen;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
    }

    private void Start()
    {
        if (player == null)
        {
            GameObject foundPlayer = GameObject.FindWithTag("Player");

            if (foundPlayer != null)
                player = foundPlayer.transform;
            else
                Debug.LogWarning($"{name}: No GameObject with tag 'Player' found.");
        }

        ApplyFacingRotation();
        ResetIdleTimer();
    }

    private void FixedUpdate()
    {
        UpdateFreezeTimer();

        if (player == null)
        {
            rb.linearVelocity = Vector2.zero;
            HandleIdleFacing();
            return;
        }

        if (isFrozen)
        {
            rb.linearVelocity = Vector2.zero;
            ApplyFacingRotation();
            return;
        }

        Vector2 toPlayer = (Vector2)(player.position - transform.position);
        float distanceToPlayer = toPlayer.magnitude;

        if (distanceToPlayer > chaseRange)
        {
            rb.linearVelocity = Vector2.zero;
            HandleIdleFacing();
            return;
        }

        idleTimer = 0f;

        UpdateFacing(toPlayer);
        ApplyFacingRotation();

        if (distanceToPlayer <= stopDistance)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 moveDirection = FacingToVector(currentFacing);
        rb.linearVelocity = moveDirection * moveSpeed;
    }

    private void UpdateFreezeTimer()
    {
        if (!isFrozen)
            return;

        frozenTimer -= Time.fixedDeltaTime;

        if (frozenTimer <= 0f)
        {
            isFrozen = false;
            frozenTimer = 0f;
        }
    }

    public void Freeze(float duration)
    {
        if (duration <= 0f)
            return;

        isFrozen = true;
        frozenTimer = duration;
        rb.linearVelocity = Vector2.zero;
    }

    public void Unfreeze()
    {
        isFrozen = false;
        frozenTimer = 0f;
    }

    private void HandleIdleFacing()
    {
        ApplyFacingRotation();

        if (!useIdleDirectionChanges)
            return;

        idleTimer -= Time.fixedDeltaTime;

        if (idleTimer <= 0f)
        {
            ChangeToRandomDirection();
            ApplyFacingRotation();
            ResetIdleTimer();
        }
    }

    private void ChangeToRandomDirection()
    {
        int newFacing = Random.Range(0, 4);

        if (newFacing == currentFacing)
        {
            newFacing = (newFacing + Random.Range(1, 4)) % 4;
        }

        currentFacing = newFacing;
    }

    private void ResetIdleTimer()
    {
        idleTimer = idleDirectionChangeInterval;
    }

    private void UpdateFacing(Vector2 directionToTarget)
    {
        float absX = Mathf.Abs(directionToTarget.x);
        float absY = Mathf.Abs(directionToTarget.y);

        if (absX > absY + axisSwitchThreshold)
        {
            currentFacing = directionToTarget.x > 0f ? 3 : 1;
        }
        else if (absY > absX + axisSwitchThreshold)
        {
            currentFacing = directionToTarget.y > 0f ? 0 : 2;
        }
    }

    private void ApplyFacingRotation()
    {
        switch (currentFacing)
        {
            case 0:
                transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                break;
            case 1:
                transform.rotation = Quaternion.Euler(0f, 0f, 90f);
                break;
            case 2:
                transform.rotation = Quaternion.Euler(0f, 0f, 180f);
                break;
            case 3:
                transform.rotation = Quaternion.Euler(0f, 0f, 270f);
                break;
        }
    }

    private Vector2 FacingToVector(int facing)
    {
        switch (facing)
        {
            case 0: return Vector2.up;
            case 1: return Vector2.left;
            case 2: return Vector2.down;
            case 3: return Vector2.right;
            default: return Vector2.zero;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, stopDistance);
    }
}