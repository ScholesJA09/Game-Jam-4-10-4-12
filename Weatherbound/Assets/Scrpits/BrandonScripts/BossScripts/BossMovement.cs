using UnityEngine;

public class BossMovement : MonoBehaviour
{
    public float speed = 3;
    public Transform[] positions;
    public Transform player;

    private int nextPosIndex = 0;
    private int prevPosIndex = 999;
    private int directionFacing = 1;

    void Start()
    {
        NextDestination();
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, positions[nextPosIndex].position, speed * Time.deltaTime);
        if (transform.position == positions[nextPosIndex].position) 
        {
            NextDestination();
        }

        if (player.position.y > transform.position.y + 5) 
        {
            directionFacing = 0;
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
        else if (player.position.y < transform.position.y - 5) 
        {
            directionFacing = 2;
            transform.rotation = Quaternion.Euler(0, 0, 180);
        }
        else if (player.position.x < transform.position.x - 2) 
        {
            directionFacing = 1;
            transform.rotation = Quaternion.Euler(0, 0, 90);
        }
        else if (player.position.x > transform.position.x + 2) 
        {
            directionFacing = 3;
            transform.rotation = Quaternion.Euler(0, 0, 270);
        }
    }

    public void NextDestination() 
    {
        prevPosIndex = nextPosIndex;
        while (nextPosIndex == prevPosIndex) 
        {
            nextPosIndex = Random.Range(0, positions.Length);
        }
    }

    public int GetDirectionFacing() 
    { 
        return directionFacing; 
    }
}
