using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Speedometer : MonoBehaviour
{
    public GameObject SpeedometerStick;
    
    //Minimalny uhol (0kmh) a max uhol (110kmh)
    private float minSpeedAngle = 10;
    private float maxSpeedAngle = -210;
    private float realSpeedAngle;
    public Controller RR;
    
    private float maxSpeed = 110f;
    private float speed = 0.0f;
    
    public Rigidbody target;     // objekt ktoreho rychlost budem zistovat

    public RectTransform stick;

    private void FixedUpdate()
    {
        speed = RR.KMH;
        updateStick();
        
        //speed = (float)Math.Round(target.velocity.magnitude * 3.6f,1);
        //Debug.Log(speed);
    }

    void updateStick()
    {
        realSpeedAngle = minSpeedAngle - maxSpeedAngle;
        float temp = speed / maxSpeed;
        stick.transform.eulerAngles = new Vector3(0, 0,(minSpeedAngle - temp * realSpeedAngle));

        //stick.transform.eulerAngles =
        //new Vector3(0, 0, Mathf.Lerp(minSpeedAngle, maxSpeedAngle, speed / maxSpeed));
    }
}
