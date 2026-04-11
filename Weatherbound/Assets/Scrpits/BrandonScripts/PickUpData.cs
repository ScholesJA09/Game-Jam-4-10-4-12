using System.Security.Cryptography.X509Certificates;
using UnityEngine;

public class PickUpData : MonoBehaviour
{
    public int pickUpType;
    /*
     * 1. experience
     * 2. health restoring item
     * 3. mana restoring item */

    private int value;

    void Start()
    {
        switch (pickUpType)
        {
            case 0:
                value = Random.Range(1, 4);
                break;
            case 1:
                value = Random.Range(5, 26);
                break;
            case 2:
            default:
                value = Random.Range(30, 80);
                break;
        }
    }

    public int GetValue() 
    {
        return value; 
    }
}
