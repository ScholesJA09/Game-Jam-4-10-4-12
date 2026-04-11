using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHp = 100;

    private UiManager uiManager;

    void Start()
    {
        StartCoroutine(GetUIHealth());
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

    public void LevelUp() 
    {
        maxHp += 10;
        ChangeHP(maxHp);
    }

    private void PreventOverheal() 
    {
        if (StatManager.curHp > maxHp)
        {
            StatManager.curHp = maxHp;
        }

        uiManager.healthBar.fillAmount = (float)StatManager.curHp / (float)maxHp;
        /*if (uiManager != null) 
        {
            uiManager.healthBar.fillAmount = (float)StatManager.curHp / (float)maxHp;
        }*/
    }

    IEnumerator GetUIHealth() 
    {
        while (uiManager == null) 
        {
            uiManager = GameObject.FindWithTag("UIcanvas").GetComponent<UiManager>();
            yield return null;
        }

        PreventOverheal();
        yield return null;
    }
}
