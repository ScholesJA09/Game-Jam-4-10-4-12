using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHp = 100;

    private UiManager uiManager;

    void Start()
    {
        StartCoroutine(GetUIHealth());
        PreventOverheal();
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

        if (uiManager != null) 
        {
            uiManager.healthBar.fillAmount = (float)StatManager.curHp / (float)maxHp;
        }
    }

    IEnumerator GetUIHealth() 
    {
        while (uiManager == null) 
        {
            uiManager = GameObject.FindWithTag("UIcanvas").GetComponent<UiManager>();
            yield return null;
        }
        
        yield return null;
    }
}
