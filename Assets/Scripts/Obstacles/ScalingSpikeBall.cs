using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScalingSpikeBall : MonoBehaviour
{
    // rotation variables
    public float rotationAngle = 90f;

    // scaling variables
    public float minScale = 0.5f,
                 maxScale = 1.5f,
                 scalingFactor = 1f,
                 scalingSpeed = 15f;
    private float currentScale;

    // delay variables
    public float scaleDelay = 2f;
    private bool isWaiting = false;
    private float timer = 0f;

    // Start is called before the first frame update
    void Start()
    {
        currentScale = minScale;
        ApplyCurrentScale();
    }

    // Update is called once per frame
    void Update()
    {
        RotateSpikeBall();

        if (isWaiting)
        {
            HandleWaiting();
        }
        else
        {
            ScaleSpikeBall();
        }
    }

    private void RotateSpikeBall()
    {
        transform.Rotate(Vector3.forward, rotationAngle * Time.deltaTime);
    }

    private void ScaleSpikeBall()
    {
        currentScale += scalingFactor * scalingSpeed * Time.deltaTime;
        currentScale = Mathf.Clamp(currentScale, minScale, maxScale);

        if (currentScale == minScale || currentScale == maxScale)
        {
            isWaiting = true;   
            scalingFactor = -scalingFactor;
        }

        ApplyCurrentScale();
    }

    private void ApplyCurrentScale()
    {
        transform.localScale = new Vector3(currentScale, currentScale, 1);
    }

    private void HandleWaiting()
    {
        timer += Time.deltaTime;
        
        if(timer >= scaleDelay)
        {
            isWaiting = false;
            timer = 0f;
        }
    }
}
