using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PatrollingSpikeBall : MonoBehaviour
{
    public float rotationAngle = 90f;
    public float patrolSpeed;
    public Vector3  pointA, pointB;
    private Vector3 targetPoint;
    // Start is called before the first frame update
    void Start()
    {
        SetPatrolPoints(); 
    }

    // Update is called once per frame
    void Update()
    {
        RotateSpike();
        PatrolSpikeBall();
    }

    private void RotateSpike()
    {
        transform.Rotate(Vector3.forward, rotationAngle * Time.deltaTime);
    }

    private void SetPatrolPoints()
    {
        //transform.position = pointA;
        targetPoint = pointB;
    }

    private void PatrolSpikeBall()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPoint, patrolSpeed * Time.deltaTime);

        if(transform.position == targetPoint)
        {
            targetPoint = (targetPoint == pointA) ? pointB : pointA;
        }
    }
}
