using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHp = 100;

    void Start()
    {
        PreventOverheal();
    }

    void Update()
    {
        
    }

    public void ChangeHP(int changeAmount) 
    {
        //use positive nums for healing, negative numbers for taking damage
        StatManager.curHp += changeAmount;
        if (StatManager.curHp <= 0) 
        {
            //death code
        }
        else 
        {
            PreventOverheal();
        }
    }

    private void PreventOverheal() 
    {
        if (StatManager.curHp > maxHp)
        {
            StatManager.curHp = maxHp;
        }
    }
}
