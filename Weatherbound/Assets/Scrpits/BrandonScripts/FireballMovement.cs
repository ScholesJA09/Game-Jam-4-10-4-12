using UnityEngine;
using UnityEngine.SceneManagement;

public class FireballMovement : MonoBehaviour
{
    public int fireSpeed = 3;
    public int baseDamage = 6;

    private int direction = 0;

    private EnemyHealth enemyHealth;
    private BossHealth bossHealth;
    private SpellHealth spellHealth;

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
        baseDamage += (StatManager.level - 1);
        if (SceneManager.GetActiveScene().name == "Scene 3")
        {
            baseDamage /= 2;
        }
        else if (SceneManager.GetActiveScene().name == "Scene 4")
        {
            baseDamage *= 2;
        }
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
        else if (collision.gameObject.CompareTag("BossSpell")) 
        {
            spellHealth = collision.gameObject.GetComponent<SpellHealth>();
            if (spellHealth != null) 
            {
                int hp = spellHealth.GetHP();
                spellHealth.TakeDamage(baseDamage);
                if (hp >= baseDamage) 
                {
                    Destroy(gameObject);
                }
            }
        }
    }
}
