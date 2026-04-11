using UnityEngine;

public class FireballMovement : MonoBehaviour
{
    public int fireSpeed = 3;

    private int direction = 0;

    void Update()
    {
        switch (direction) 
        {
            case 0:
                transform.Translate(Vector3.up * fireSpeed * Time.deltaTime);
                break;
            case 1:
                transform.Translate(Vector3.left * fireSpeed * Time.deltaTime);
                break;
            case 2:
                transform.Translate(Vector3.down * fireSpeed * Time.deltaTime);
                break;
            case 3:
                transform.Translate(Vector3.right * fireSpeed * Time.deltaTime);
                break;
        }
    }

    public void SetDirection(int direction) 
    {
        this.direction = direction;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Wall")) 
        {
            Destroy(gameObject);
        }
        else if (collision.gameObject.CompareTag("Enemy")) //not needed if taking damage is done in a script on the enemy 
        {
            //make the enemy take damage
            Destroy(gameObject);
        }
    }
}
