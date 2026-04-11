using UnityEngine;

public class WaveMovement : MonoBehaviour
{
    public int waveSpeed = 3;
    public float lifeTime = 1f; //to avoid cases where the wave never reaches a wall

    private int direction = 0;
    private float time = 0;

    void Update()
    {
        transform.Translate(Vector3.up * waveSpeed * Time.deltaTime);
    }

    public void SetDirection(int direction)
    {
        this.direction = direction;
        switch (direction)
        {
            case 1:
                transform.rotation = Quaternion.Euler(0, 0, 90);
                break;
            case 2:
                transform.rotation = Quaternion.Euler(0, 0, 180);
                break;
            case 3:
                transform.rotation = Quaternion.Euler(0, 0, 270);
                break;
        }
        time += Time.deltaTime;
        if (time >= lifeTime) 
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(UnityEngine.Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }
}
