using UnityEngine;

public class Tornado : MonoBehaviour
{
    public float lifeTime; //how long it lasts
    //lifeTime should be <= the movement script's cooldownTime

    private float time;

    void Update()
    {
        time += Time.deltaTime;
        if (time >= lifeTime) 
        {
            Destroy(gameObject);
        }
    }
}
