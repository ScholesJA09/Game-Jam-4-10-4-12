using UnityEngine;
using UnityEngine.SceneManagement;

public class Tornado : MonoBehaviour
{
    public float lifeTime; //how long it lasts
    //lifeTime should be <= the movement script's cooldownTime
    public int baseDamage = 14;

    private float time;

    private EnemyHealth enemyHealth;
    private BossHealth bossHealth;
    private SpellHealth spellHealth;

    private void Start()
    {
        baseDamage += (StatManager.level + (StatManager.level / 2));
        if (SceneManager.GetActiveScene().name == "Scene 2")
        {
            baseDamage *= 2;
        }
        else if (SceneManager.GetActiveScene().name == "Scene 4")
        {
            baseDamage /= 2;
        }
    }

    void Update()
    {
        time += Time.deltaTime;
        if (time >= lifeTime) 
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy")) 
        {
            enemyHealth = collision.gameObject.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(baseDamage);
            }
        }
        else if (collision.gameObject.CompareTag("Boss")) 
        {
            bossHealth = collision.gameObject.GetComponent<BossHealth>();
            if (bossHealth != null)
            {
                bossHealth.TakeDamage(baseDamage);
            }
        }
        else if (collision.gameObject.CompareTag("BossSpell")) 
        {
            spellHealth = collision.gameObject.GetComponent<SpellHealth>();
            if (spellHealth != null) 
            {
                spellHealth.TakeDamage(baseDamage);
            }
        }
    }
}
