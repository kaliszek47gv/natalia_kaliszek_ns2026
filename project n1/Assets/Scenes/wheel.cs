using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class wheel : MonoBehaviour
{
    public bool canSteer;
    public WheelCollider collider;
    public Transform render;
    void Update()
    {
       if (canSteer)
        {
            render.localEulerAngles = new Vector3(render.localEulerAngles.x, collider.steerAngle - render.localEulerAngles.z, render.localEulerAngles.z);
        }
        render.Rotate(collider.rpm / 60 * 360 * Time.deltaTime, 0, 0);
    }
}
