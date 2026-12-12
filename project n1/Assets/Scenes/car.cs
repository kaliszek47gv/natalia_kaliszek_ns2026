using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class car : MonoBehaviour
{
    public float driveSpeed = 1000;
    public float steerSpeed = 40;

    public List<wheel> wheels;
    public Rigidbody rb;
    public Transform centerOfMass;

    // Update is called once per frame
    private void FixedUpdate()
    {
        float inputV = Input.GetAxis("Vertical") * driveSpeed;
        float inputX = Input.GetAxis("Horizontal") * steerSpeed;

        foreach (wheel wheel in wheels)
        {
            wheel.collider.motorTorque = inputV;

            if (wheel.canSteer)
            {
                wheel.collider.steerAngle = inputX;
            }
        }
        rb.centerOfMass = centerOfMass.localPosition;
    }
}
