using UnityEngine;

public class SpellHealth : MonoBehaviour
{
    public int maxHp = 20;
    public GameObject hpDrop;
    public int healthDropChance = 20;
    public GameObject manaDrop;
    public int manaDropChance = 20;

    private int curHp = 20;
    private int rand = 0;

    void Start()
    {
        curHp = maxHp;
    }

    public int GetHP() 
    { 
        return curHp; 
    }

    public void TakeDamage(int damage) 
    {
        curHp -= damage;
        if (curHp <= 0) 
        {
            rand = Random.Range(1, 101);
            if (rand <= healthDropChance)
            {
                Instantiate(hpDrop, transform.position, Quaternion.identity);
            }
            else if (rand <= manaDropChance + healthDropChance) 
            {
                Instantiate(manaDrop, transform.position, Quaternion.identity);
            }
            Destroy(gameObject);
        }
    }
}
