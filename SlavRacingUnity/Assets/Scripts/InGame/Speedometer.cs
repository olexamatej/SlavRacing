using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Speedometer : MonoBehaviour
{
    public GameObject SpeedometerStick;
    
    //Minimalny uhol (0kmh) a max uhol (110kmh)
    public float minSpeedAngle = 10;
    public float maxSpeedAngle = -210;
    
    public float maxSpeed = 0.0f;
    private float speed = 0.0f;
    
    public Rigidbody target;     // objekt ktoreho rychlost budem zistovat

    public RectTransform stick;
    
    void FixedUpdate()
    {   
        
        speed = (float)Math.Round(target.velocity.magnitude * 3.6f,1);
        //Debug.Log(speed);
        
        if(speed != null){
            stick.localEulerAngles =
                new Vector3(0, 0, Mathf.Lerp(minSpeedAngle, maxSpeedAngle, speed / maxSpeed));
        }
        
    }
}
