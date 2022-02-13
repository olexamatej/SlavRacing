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
    private Controller RR;
    
    private float maxSpeed = 110f;
    public float speed = 0.0f;

    private Rigidbody target;     // objekt ktoreho rychlost budem zistovat

    public RectTransform stick;

    void start()
    {
        //target = GameObject.FindGameObjectWithTag("autoObj").transform.parent.gameObject.GetComponent<Rigidbody>();//dynamicky zistí rigidbody a controller aktualneho auta
        //RR = GameObject.FindGameObjectWithTag("autoObj").transform.parent.gameObject.GetComponent<Controller>();
    }

    private void FixedUpdate()
    {
        target = GameObject.FindGameObjectWithTag("autoObj").transform.parent.gameObject.GetComponent<Rigidbody>();//toto je neskutoène retardovane ale nwm jak to zatial zrobit inak aby nehadzalo errory
        RR = GameObject.FindGameObjectWithTag("autoObj").transform.parent.gameObject.GetComponent<Controller>();

        speed = (float)Math.Round(RR.KMH, 2);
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
