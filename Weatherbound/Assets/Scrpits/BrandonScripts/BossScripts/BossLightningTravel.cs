using UnityEngine;

public class BossLightningTravel : MonoBehaviour
{
    public int direction = 0;
    public int speed = 12;
    public int damage = 10;

    private PlayerHealth health;

    void Start()
    {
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
            case 4:
                transform.rotation = Quaternion.Euler(0, 0, 45);
                break;
            case 5:
                transform.rotation = Quaternion.Euler(0, 0, 135);
                break;
            case 6:
                transform.rotation = Quaternion.Euler(0, 0, 225);
                break;
            case 7:
                transform.rotation = Quaternion.Euler(0, 0, 315);
                break;
        }
    }

    void Update()
    {
        transform.Translate(Vector3.up * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Wall")) 
        {
            Destroy(gameObject);
        }
        else if (collision.gameObject.CompareTag("Player")) 
        {
            health = collision.gameObject.GetComponent<PlayerHealth>();
            if (health != null) 
            {
                health.ChangeHP(damage * -1);
            }
            Destroy(gameObject);
        }
    }
}
