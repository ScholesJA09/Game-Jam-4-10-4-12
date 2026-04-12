using System.Collections;
using UnityEngine;

public class BossAttacks : MonoBehaviour
{
    public float castDelay = 1.0f;

    public GameObject homingFire;
    public GameObject wave;
    public GameObject[] lightning;
    public GameObject tornado;

    private int lastCast = 4;
    private int rand = 0;
    private float time = 0;
    private bool isCasting = false;

    private BossMovement movement;
    private BossWave bossWave;

    void Start()
    {
        StatManager.activeTornado = false;
        movement = GetComponent<BossMovement>();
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
                GameObject newWave = Instantiate(wave, transform.position, Quaternion.identity);
                bossWave = newWave.GetComponent<BossWave>();
                bossWave.SetDirection(movement.GetDirectionFacing());
                //Slow(.2f);
                break;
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
