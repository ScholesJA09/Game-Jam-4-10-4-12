using System.Collections;
using UnityEngine;

public class BossHomingFire : MonoBehaviour
{
    public float speed = 2;
    public float lifeTime = 1;
    public int damage = 24;

    private float time = 0;

    private Transform player;
    private PlayerHealth health;

    void Start()
    {
        player = GameObject.FindWithTag("Player").GetComponent<Transform>();
        //StartCoroutine(FindPlayer());
    }

    void Update()
    {
        if (player != null) 
        {
            transform.position = Vector3.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
            time += Time.deltaTime;
            if (time >= lifeTime) 
            {
                Destroy(gameObject);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player")) 
        {
            health = collision.gameObject.GetComponent<PlayerHealth>();
            if (health != null) 
            {
                health.ChangeHP(damage * -1);
            }
            Destroy(gameObject);
        }
        if (collision.gameObject.CompareTag("Wall")) 
        {
            Destroy(gameObject);
        }
    }

    /*IEnumerator FindPlayer() 
    {
        while (player == null) 
        {
            player = GameObject.FindWithTag("Player").GetComponent<Transform>();
            yield return null;
        }

        yield return null;
    }*/
}
