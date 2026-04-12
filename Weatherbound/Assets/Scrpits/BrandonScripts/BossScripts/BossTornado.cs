using System.Collections;
using UnityEngine;

public class BossTornado : MonoBehaviour
{
    public int damage = 29;
    public float growthRate = 1.1f;

    private PlayerHealth health;

    void Start()
    {
        StartCoroutine(Growth());    
    }

    /*void Update()
    {
        transform.localScale *= growthRate;
    }*/

    IEnumerator Growth() 
    {
        while (true) 
        {
            transform.localScale *= (growthRate / 100) + 1;
            yield return null;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Wall") || collision.gameObject.CompareTag("Tornado")) 
        {
            StatManager.activeTornado = false;
            Destroy(gameObject);
        }
        else if (collision.gameObject.CompareTag("Player")) 
        {
            health = collision.gameObject.GetComponent<PlayerHealth>();
            if (health != null) 
            {
                health.ChangeHP(damage * -1);
            }
            StatManager.activeTornado = false;
            Destroy(gameObject);
        }
    }
}
