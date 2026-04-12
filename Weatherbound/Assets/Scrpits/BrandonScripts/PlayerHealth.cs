using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public int maxHp = 100;
    public AudioClip healSound;
    public AudioClip hurtSound;

    private AudioSource audioSource;
    private UiManager uiManager;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        StartCoroutine(GetUIHealth());
    }

    public void ChangeHP(int changeAmount) 
    {
        //use positive nums for healing, negative numbers for taking damage
        StatManager.curHp += changeAmount;

        if (changeAmount > 0) 
        {
            audioSource.clip = healSound;
        }
        else 
        {
            audioSource.clip = hurtSound;
        }
        audioSource.Play();

        if (StatManager.curHp <= 0)
        {
            SceneManager.LoadScene("Game Over Screen");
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
