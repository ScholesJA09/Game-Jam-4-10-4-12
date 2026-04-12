using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BossHealth : MonoBehaviour
{
    public Image healthBar;

    public int maxHp = 500;

    private int curHp = 500;

    void Start()
    {
        curHp = maxHp;
    }

    void Update()
    {
        
    }

    public void TakeDamage(int damage) 
    {
        curHp -= damage;

        if (curHp <= 0) 
        {
            SceneManager.LoadScene("Title Screen"); //Replace with win screen
        }

        healthBar.fillAmount = (float)curHp / (float)maxHp;
    }
}
