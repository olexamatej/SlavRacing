using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;

public class Controller : MonoBehaviour
{
    internal enum driveType
    {
        frontWheelDrive,
        rearWheelDrive,
        allWheelDrive
    }

    [SerializeField] driveType drive;
    
    public float handBrakeFrictionMultiplier = 2;
    private InputManager IM;
    public PauseMenu PM;
    public WheelCollider[] wheels = new WheelCollider[4];
    public float motorTorque = 2000;
    public float maxSteeringAngle;
    public float radius = 6;
    private Rigidbody rigidbody;
    public float KMH;
    public GameObject[] wheelMesh = new GameObject[4];

    private WheelFrictionCurve forwardFriction, sidewaysFriction;
    void Start()
    {
        getObjects();
        StartCoroutine(timedLoop());
    }

    private void FixedUpdate()
    {
        animateWheels();
        moveVehicle();
        steerVehicle();
        adjustTraction();

        if (Input.GetKey(KeyCode.R))
        {
            PM.RestartGame();
        }
    }

    private void moveVehicle()
    {
        
        if (drive == driveType.allWheelDrive)
        {
            for (int i = 0;i < wheels.Length; i++)
            {
                wheels[i].motorTorque = IM.vertical * (motorTorque / 4);
            }    
        }
        
        else if (drive == driveType.rearWheelDrive)
        {
            for (int i = 2;i < wheels.Length; i++)
            {
                wheels[i].motorTorque = IM.vertical * (motorTorque / 2);
            }   
        }
        else
        {
            for (int i = 0;i < wheels.Length-2; i++)
            {
                wheels[i].motorTorque = IM.vertical * (motorTorque / 2);
            } 
        }

        KMH = rigidbody.velocity.magnitude * 3.6f;
    }
    //Acerman steering formula ctrl c ctrl v combo
    private void steerVehicle()
    {
        if (IM.horizontal > 0)
        {
            wheels[0].steerAngle = Mathf.Rad2Deg * Mathf.Atan(2.55f / (radius + (1.5f / 2)))* IM.horizontal;
            wheels[1].steerAngle = Mathf.Rad2Deg * Mathf.Atan(2.55f / (radius - (1.5f / 2)))* IM.horizontal;
        }
        else if (IM.horizontal < 0)
        {
            wheels[0].steerAngle = Mathf.Rad2Deg * Mathf.Atan(2.55f / (radius - (1.5f / 2)))* IM.horizontal;
            wheels[1].steerAngle = Mathf.Rad2Deg * Mathf.Atan(2.55f / (radius + (1.5f / 2)))* IM.horizontal;
        }
        else
        {
            wheels[0].steerAngle = 0;
            wheels[0].steerAngle = 0;
        }
    }
    
    void animateWheels()
    {
        Vector3 wheelPosition = Vector3.zero;
        Quaternion wheelRotation = Quaternion.identity;

        for (int i = 0; i < 4; i++)
        {
            wheels[i].GetWorldPose(out wheelPosition, out wheelRotation);
            wheelMesh[i].transform.position = wheelPosition;
            wheelMesh[i].transform.rotation = wheelRotation;
        }
    }

    private void getObjects()
    {
        IM = GetComponent<InputManager>();
        rigidbody = GetComponent<Rigidbody>();
    }
    
    //DRIFTING
    
     private float driftFactor;

    private void adjustTraction(){
           
        float driftSmothFactor = .7f * Time.deltaTime;

		if(IM.handBrake){
            sidewaysFriction = wheels[0].sidewaysFriction;
            forwardFriction = wheels[0].forwardFriction;

            float velocity = 0;
            sidewaysFriction.extremumValue =sidewaysFriction.asymptoteValue = forwardFriction.extremumValue = forwardFriction.asymptoteValue =
                Mathf.SmoothDamp(forwardFriction.asymptoteValue,driftFactor * handBrakeFrictionMultiplier,ref velocity ,driftSmothFactor );

            for (int i = 0; i < 4; i++) {
                wheels [i].sidewaysFriction = sidewaysFriction;
                wheels [i].forwardFriction = forwardFriction;
            }

            sidewaysFriction.extremumValue = sidewaysFriction.asymptoteValue = forwardFriction.extremumValue = forwardFriction.asymptoteValue =  1.1f;
               
            for (int i = 0; i < 2; i++) {
                wheels [i].sidewaysFriction = sidewaysFriction;
                wheels [i].forwardFriction = forwardFriction;
            }
            rigidbody.AddForce(transform.forward * (KMH / 400) * 40000 );
		}
           
        else{

			forwardFriction = wheels[0].forwardFriction;
			sidewaysFriction = wheels[0].sidewaysFriction;

			forwardFriction.extremumValue = forwardFriction.asymptoteValue = sidewaysFriction.extremumValue = sidewaysFriction.asymptoteValue = 
                ((KMH * handBrakeFrictionMultiplier) / 300) + 1;

			for (int i = 0; i < 4; i++) {
				wheels [i].forwardFriction = forwardFriction;
				wheels [i].sidewaysFriction = sidewaysFriction;

			}
        }
        for(int i = 2;i<4 ;i++){

            WheelHit wheelHit;

            wheels[i].GetGroundHit(out wheelHit);            

			if(wheelHit.sidewaysSlip < 0 )	driftFactor = (1 + -IM.horizontal) * Mathf.Abs(wheelHit.sidewaysSlip) ;

			if(wheelHit.sidewaysSlip > 0 )	driftFactor = (1 + IM.horizontal )* Mathf.Abs(wheelHit.sidewaysSlip );
		}
        
	}
    
    //
        private IEnumerator timedLoop(){
            while(true){
                yield return new WaitForSeconds(.7f);
                radius = 6 + KMH / 20;
            }
        }
}
