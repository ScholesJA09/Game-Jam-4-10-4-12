using System.Collections;
using UnityEngine;

public class PickUpItems : MonoBehaviour
{
    public AudioClip levelSound;

    private AudioSource audioSource;
    private PlayerHealth playerHealth;
    private Playermovement playerMovement;
    private UiManager uiManager;
    private PickUpData pickUpData;
    private SceneChanger sceneChanger;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        playerHealth = GetComponent<PlayerHealth>();
        playerMovement = GetComponent<Playermovement>();
        StartCoroutine(GetUILevel());
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("PickUp")) 
        {
            pickUpData = collision.gameObject.GetComponent<PickUpData>();
            if (pickUpData != null) 
            {
                int val = pickUpData.GetValue();
                switch (pickUpData.pickUpType) 
                {
                    case 0:
                        StatManager.exp += val;
                        if (StatManager.exp >= StatManager.expToNext) 
                        {
                            LevelUp();
                        }
                        SetLevelUi();
                        break;
                    case 1:
                        playerHealth.ChangeHP(val);
                        break;
                    case 2:
                        playerMovement.ChangeMana(val);
                        break;
                    case 3:
                        StatManager.keys += 1;
                        break;
                }
            }
            Destroy(collision.gameObject);
        }
        else if (collision.gameObject.CompareTag("SceneChanger")) 
        {
            sceneChanger = collision.gameObject.GetComponent<SceneChanger>();
            if (sceneChanger != null) 
            {
                string name = sceneChanger.gateName;
                sceneChanger.ChangeScene(name);
            }
        }
    }

    public void LevelUp() 
    {
        StatManager.level += 1;
        StatManager.exp -= StatManager.expToNext;
        StatManager.expToNext += StatManager.level;

        playerHealth.LevelUp();
        playerMovement.LevelUp();

        if (StatManager.exp > StatManager.expToNext) 
        {
            LevelUp();
        }
        audioSource.clip = levelSound;
        audioSource.Play();
    }

    private void SetLevelUi() 
    {
        uiManager.xpBar.fillAmount = (float)StatManager.exp / (float)StatManager.expToNext;
        uiManager.levelNum.text = StatManager.level.ToString();
    }

    IEnumerator GetUILevel()
    {
        while (uiManager == null)
        {
            uiManager = GameObject.FindWithTag("UIcanvas").GetComponent<UiManager>();
            yield return null;
        }

        SetLevelUi();
        yield return null;
    }
}
