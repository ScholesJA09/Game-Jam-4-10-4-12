using System.Collections;
using UnityEngine;

public class PickUpItems : MonoBehaviour
{
    private PlayerHealth playerHealth;
    private Playermovement playerMovement;
    private PickUpData pickUpData;

    private void Start()
    {
        playerHealth = GetComponent<PlayerHealth>();
        playerMovement = GetComponent<Playermovement>();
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
                        if (StatManager.exp > StatManager.expToNext) 
                        {
                            LevelUp();
                        }
                        break;
                    case 1:
                        playerHealth.ChangeHP(val);
                        break;
                    case 2:
                    default:
                        playerMovement.ChangeMana(val);
                        break;
                }
            }
            Destroy(collision.gameObject);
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
    }
}
