using UnityEngine;
using UnityEngine.InputSystem;

public class Playermovement : MonoBehaviour
{
    private Vector2 movementInput = Vector2.zero;

    // makes a version of movementInput that I can read and give to another class.
    public Vector2 movementInputToPass => movementInput;

    private Vector3 playerVelocity;
    [SerializeField] private float playerSpeed = 2.0f;
    Rigidbody2D rb;
    //public bool isFacingLeft = true;

    public GameObject fireball;

    private FireballMovement fireballMovement;

    private int directionFacing = 0; 
    /* 0 = up
     * 1 = left
     * 2 = down
     * 3 = right */

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        movementInput = context.ReadValue<Vector2>();
    }

    public void CastFire(InputAction.CallbackContext context)
    {
        if (context.performed) 
        {
            GameObject fire = Instantiate(fireball, transform.position, Quaternion.identity);
            fireballMovement = fire.GetComponent<FireballMovement>();
            fireballMovement.SetDirection(directionFacing);
        }
    }

    void FixedUpdate()
    {

        var direction = new Vector3(movementInput.x * playerSpeed, movementInput.y * playerSpeed, 0).normalized;
        rb.linearVelocity = direction * playerSpeed;
        //Flip();

        if (direction.y > 0)
        {
            directionFacing = 0;
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
        else if (direction.y < 0)
        {
            directionFacing = 2;
            transform.rotation = Quaternion.Euler(0, 0, 180);
        }
        else if (direction.x < 0) 
        {
            directionFacing = 1;
            transform.rotation = Quaternion.Euler(0, 0, 90);
        }
        else if (direction.x > 0) 
        {
            directionFacing = 3;
            transform.rotation = Quaternion.Euler(0, 0, 270);
        }
    }

    /*private void Flip()
    {
        if ((isFacingLeft == true && movementInput.x > 0f) || (isFacingLeft == false && movementInput.x < 0f))
        {
            isFacingLeft = !isFacingLeft;
            Vector3 localScale = transform.localScale;
            localScale.x *= -1f;
            transform.localScale = localScale;
        }
    }*/
}
