using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    public string gateName;

    public void ChangeScene(string sceneName) 
    {
        SceneManager.LoadScene(sceneName);
    }

    public void ResetStats()
    {
        StatManager.curHp = 100;
        StatManager.curMana = 100;
        StatManager.level = 1;
        StatManager.exp = 0;
        StatManager.expToNext = 6;
        StatManager.keys = 0;
    }

    public void ExitGame() 
    {
        Application.Quit();
    }
}
