using UnityEngine;

public class SpellHealth : MonoBehaviour
{
    public int maxHp = 20;

    private int curHp = 20;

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
            Destroy(gameObject);
        }
    }
}
