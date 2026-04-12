using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class WaveMovement : MonoBehaviour
{
    public int waveSpeed = 3;
    public float lifeTime = 1f; //to avoid cases where the wave never reaches a wall

    private int direction = 0;
    private float time = 0;

    private EnemyChase enemyChase;
    private EnemyHealth health;
    private BossAttacks bossAttacks;
    private SpellHealth spellHealth;

    void Update()
    {
        transform.Translate(Vector3.up * waveSpeed * Time.deltaTime);
        time += Time.deltaTime;
        if (time >= lifeTime)
        {
            Destroy(gameObject);
        }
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

    private void OnCollisionEnter2D(UnityEngine.Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
        else if (collision.gameObject.CompareTag("Enemy")) 
        {
            if (SceneManager.GetActiveScene().name == "Scene 2") 
            {
                Destroy(gameObject);
            }
            else if (SceneManager.GetActiveScene().name == "Scene 3") 
            {
                health = collision.gameObject.GetComponent<EnemyHealth>();
                if (health != null) 
                {
                    health.TakeDamage(StatManager.level * 2);
                }
            }
            else if (SceneManager.GetActiveScene().name == "Scene 4")
            {
                enemyChase = collision.gameObject.GetComponent<EnemyChase>();
                if (enemyChase != null)
                {
                    enemyChase.Freeze((float)StatManager.level * 1.5f);
                }
                Destroy(gameObject);
            }
        }
        else if (collision.gameObject.CompareTag("Boss")) 
        {
            bossAttacks = collision.gameObject.GetComponent<BossAttacks>();
            if (bossAttacks != null) 
            {
                bossAttacks.Slow(StatManager.level * .25f);
            }
            Destroy(gameObject);
        }
        else if (collision.gameObject.CompareTag("BossSpell")) 
        {
            spellHealth = collision.gameObject.GetComponent<SpellHealth>();
            if (spellHealth != null) 
            {
                spellHealth.TakeDamage(StatManager.level * (StatManager.level + 1));
            }
        }
    }
}
