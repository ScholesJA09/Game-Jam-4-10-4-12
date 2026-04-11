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

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        movementInput = context.ReadValue<Vector2>();
    }

    void FixedUpdate()
    {

        var direction = new Vector3(movementInput.x * playerSpeed, movementInput.y * playerSpeed, 0).normalized;
        //Vector3 move = new Vector3(movementInput.x * playerSpeed, movementInput.y * playerSpeed, 0);
        rb.linearVelocity = direction * playerSpeed;
        //Flip();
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
