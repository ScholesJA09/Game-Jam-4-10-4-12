using UnityEngine;

public class BossMovement : MonoBehaviour
{
    public float speed = 3;
    public Transform[] positions;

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
    }

    public void NextDestination() 
    {
        prevPosIndex = nextPosIndex;
        while (nextPosIndex == prevPosIndex) 
        {
            nextPosIndex = Random.Range(0, positions.Length);
        }
    }
}
