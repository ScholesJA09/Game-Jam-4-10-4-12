using System.Collections;
using UnityEngine;

public class BossAttacks : MonoBehaviour
{
    public float castDelay = 1.0f;

    public GameObject homingFire;
    public GameObject[] lightning;
    public GameObject tornado;

    private int lastCast = 4;
    private int rand = 0;
    private float time = 0;
    private bool isCasting = false;

    void Start()
    {
        StatManager.activeTornado = false;    
    }

    void Update()
    {
        if (isCasting == false && StatManager.activeTornado == false) 
        {
            time += Time.deltaTime;
        }
        if (time >= castDelay) 
        {
            time = 0;
            CastSpell();
        }
    }

    private void CastSpell() 
    {
        do
        {
            rand = Random.Range(0, 4);
        } while (rand == lastCast);
        
        switch(rand) 
        {
            case 0:
                Instantiate(homingFire, transform.position, Quaternion.identity);
                Slow(.5f);
                break;
            case 1:
                //water spell
                //break;
            case 2:
                StartCoroutine(LightningSpell());
                break;
            case 3:
                Instantiate(tornado, transform);
                StatManager.activeTornado = true;
                break;
            default:
                break;
        }
        lastCast = rand;
    }

    public void Slow(float delay) 
    {
        time -= delay;
    }

    IEnumerator LightningSpell() 
    {
        isCasting = true;

        for (int i = 0; i < 4; i++)
        {
            Instantiate(lightning[i], transform.position, Quaternion.identity);
        }
        yield return new WaitForSeconds(0.75f);
        for (int i = 4; i < lightning.Length; i++)
        {
            Instantiate(lightning[i], transform.position, Quaternion.identity);
        }

        isCasting = false;
        yield return null;
    }
}
