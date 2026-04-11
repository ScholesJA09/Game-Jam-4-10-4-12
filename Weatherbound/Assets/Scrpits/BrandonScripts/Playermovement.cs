using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Playermovement : MonoBehaviour
{
    private Vector2 movementInput = Vector2.zero;

    // makes a version of movementInput that I can read and give to another class.
    public Vector2 movementInputToPass => movementInput;

    private Vector3 playerVelocity;
    [SerializeField] private float playerSpeed = 2.0f;
    public float cooldownTime = .75f;
    Rigidbody2D rb;

    public GameObject fireball;
    public GameObject wave;
    //public GameObject lightning;
    public GameObject tornado;

    private FireballMovement fireballMovement;
    private WaveMovement waveMovement;

    private bool onCooldown = false;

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
        if (context.performed && onCooldown == false) 
        {
            GameObject fire = Instantiate(fireball, transform.position, Quaternion.identity);
            fireballMovement = fire.GetComponent<FireballMovement>();
            fireballMovement.SetDirection(directionFacing);
            StartCoroutine(Cooldown());
        }
    }

    public void CastWater(InputAction.CallbackContext context) 
    {
        if (context.performed && onCooldown == false)
        {
            GameObject water = Instantiate(wave, transform.position, Quaternion.identity);
            waveMovement = water.GetComponent<WaveMovement>();
            waveMovement.SetDirection(directionFacing);
            StartCoroutine(Cooldown());
        }
    }

    public void CastLightning(InputAction.CallbackContext context) 
    {
        if (context.performed && onCooldown == false)
        {
            //Code for lightning goes here

            StartCoroutine(Cooldown());
        }
    }

    public void CastWind(InputAction.CallbackContext context) 
    {
        if (context.performed && onCooldown == false)
        {
            Instantiate(tornado, transform);
            StartCoroutine(Cooldown());
        }
    }

    void FixedUpdate()
    {

        var direction = new Vector3(movementInput.x * playerSpeed, movementInput.y * playerSpeed, 0).normalized;
        rb.linearVelocity = direction * playerSpeed;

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

    IEnumerator Cooldown() 
    {
        onCooldown = true;
        yield return new WaitForSeconds(cooldownTime);
        onCooldown = false;
        yield return null;
    }
}
