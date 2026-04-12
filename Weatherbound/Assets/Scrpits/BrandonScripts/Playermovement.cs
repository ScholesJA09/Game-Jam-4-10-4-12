using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Playermovement : MonoBehaviour
{
    private Vector2 movementInput = Vector2.zero;

    // makes a version of movementInput that I can read and give to another class.
    public Vector2 movementInputToPass => movementInput;

    private Vector3 playerVelocity;
    public int maxMp = 100;
    [SerializeField] private float playerSpeed = 2.0f;
    public float cooldownTime = .75f;
    public float manaRegenRate = .4f;
    Rigidbody2D rb;

    public GameObject fireball;
    public int fireManaCost = 5;
    public GameObject wave;
    public int waveManaCost = 8;
    public GameObject[] lightning;
    public int lightningManaCost = 17;
    public GameObject tornado;
    public int tornadoManaCost = 11;

    private FireballMovement fireballMovement;
    private WaveMovement waveMovement;

    private UiManager uiManager;

    private bool onCooldown = false;
    private bool recovering = false; //prevents the regen coroutine from running multiple times at once

    private int directionFacing = 0; 
    /* 0 = up
     * 1 = left
     * 2 = down
     * 3 = right */

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        StartCoroutine(GetUIMana());
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        movementInput = context.ReadValue<Vector2>();
    }

    public void CastFire(InputAction.CallbackContext context)
    {
        if (context.performed && onCooldown == false && StatManager.curMana >= fireManaCost) 
        {
            GameObject fire = Instantiate(fireball, transform.position, Quaternion.identity);
            fireballMovement = fire.GetComponent<FireballMovement>();
            fireballMovement.SetDirection(directionFacing);
            StartCoroutine(Cooldown());

            ChangeMana(fireManaCost * -1);
            if (recovering == false) 
            {
                StartCoroutine(PassiveManaRegen());
            }
        }
    }

    public void CastWater(InputAction.CallbackContext context) 
    {
        if (context.performed && onCooldown == false && StatManager.curMana >= waveManaCost)
        {
            GameObject water = Instantiate(wave, transform.position, Quaternion.identity);
            waveMovement = water.GetComponent<WaveMovement>();
            waveMovement.SetDirection(directionFacing);
            StartCoroutine(Cooldown());

            ChangeMana(waveManaCost * -1);
            if (recovering == false)
            {
                StartCoroutine(PassiveManaRegen());
            }
        }
    }

    public void CastLightning(InputAction.CallbackContext context) 
    {
        if (context.performed && onCooldown == false && StatManager.curMana >= lightningManaCost)
        {
            for (int i = 0; i < lightning.Length; i++) 
            {
                Instantiate(lightning[i], transform.position, Quaternion.identity);
            }
            StartCoroutine(Cooldown());

            ChangeMana(lightningManaCost * -1);
            if (recovering == false)
            {
                StartCoroutine(PassiveManaRegen());
            }
        }
    }

    public void CastWind(InputAction.CallbackContext context) 
    {
        if (context.performed && onCooldown == false && StatManager.curMana >= tornadoManaCost)
        {
            Instantiate(tornado, transform);
            StartCoroutine(Cooldown());

            ChangeMana(tornadoManaCost * -1);
            if (recovering == false)
            {
                StartCoroutine(PassiveManaRegen());
            }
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

    IEnumerator PassiveManaRegen() 
    {
        recovering = true;
        while (StatManager.curMana < maxMp) 
        {
            ChangeMana(1);
            yield return new WaitForSeconds(manaRegenRate);
        }

        recovering = false;
        yield return null;
    }

    IEnumerator Cooldown() 
    {
        onCooldown = true;
        yield return new WaitForSeconds(cooldownTime);
        onCooldown = false;
        yield return null;
    }

    public void ChangeMana(int amount) 
    {
        StatManager.curMana += amount;
        PreventOvermana();
    }

    public void LevelUp() 
    {
        maxMp += 10;
        ChangeMana(maxMp);
    }

    private void PreventOvermana() 
    {
        if (StatManager.curMana > maxMp)
        {
            StatManager.curMana = maxMp;
        }

        //if (uiManager != null)
        //{
        uiManager.manaBar.fillAmount = (float)StatManager.curMana / (float)maxMp;
        //}
    }

    IEnumerator GetUIMana() 
    {
        while (uiManager == null)
        {
            uiManager = GameObject.FindWithTag("UIcanvas").GetComponent<UiManager>();
            yield return null;
        }

        PreventOvermana();
        if (StatManager.curMana < maxMp && recovering == false) 
        {
            StartCoroutine(PassiveManaRegen());
        }
        yield return null;
    }

    public void StartRegen() 
    {
        if (recovering == false) 
        {
            StartCoroutine(PassiveManaRegen());
        }
    }
}
