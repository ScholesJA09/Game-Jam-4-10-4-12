using UnityEngine;

public class BossWave : MonoBehaviour
{
    public int speed = 10;
    public int mpDrain = 10;

    private int direction = 0;

    private Playermovement playermovement;

    void Update()
    {
        transform.Translate(Vector3.up * speed * Time.deltaTime);
    }

    public void SetDirection(int direction)
    {
        this.direction = direction;
        switch (direction)
        {
            case 1:
                transform.rotation = Quaternion.Euler(0, 0, 90);
                break;
            case 2:
                transform.rotation = Quaternion.Euler(0, 0, 180);
                break;
            case 3:
                transform.rotation = Quaternion.Euler(0, 0, 270);
                break;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Wall")) 
        {
            Destroy(gameObject);
        }
        else if (collision.gameObject.CompareTag("Player")) 
        {
            playermovement = collision.gameObject.GetComponent<Playermovement>();
            if (playermovement != null) 
            {
                playermovement.ChangeMana(mpDrain * -1);
                playermovement.StartRegen();
            }
            Destroy(gameObject);
        }
    }
}
