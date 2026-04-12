using UnityEngine;
using UnityEngine.SceneManagement;

public class LightningMovement : MonoBehaviour
{
    public int direction = 0;
    public int speed = 15;
    public int baseDamage = 3;

    private EnemyHealth enemyHealth;
    private BossHealth bossHealth;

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
        }

        baseDamage += (StatManager.level + (StatManager.level / 4));

        if (SceneManager.GetActiveScene().name == "Scene 2") 
        {
            baseDamage /= 2;
        }
        else if (SceneManager.GetActiveScene().name == "Scene 3")
        {
            baseDamage *= 2;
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
        else if (collision.gameObject.CompareTag("Enemy"))
        {
            enemyHealth = collision.gameObject.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(baseDamage);
            }

            Destroy(gameObject);
        }
        else if (collision.gameObject.CompareTag("Boss")) 
        {
            bossHealth = collision.gameObject.GetComponent<BossHealth>();
            if (bossHealth != null)
            {
                bossHealth.TakeDamage(baseDamage);
            }

            Destroy(gameObject);
        }
    }
}
