using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarControl : MonoBehaviour
{
    private const string HORIZONTAL = "Horizontal";
    private const string VERTICAL = "Vertical";

    private float horizontalInput;
    private float verticalInput;
    private float currentSteerAngle;
    private float currentbreakForce;
    private bool isBreaking;

    [SerializeField] private float motorForce;
    [SerializeField] private float breakForce;
    [SerializeField] private float maxSteerAngle;

    [SerializeField] private WheelCollider Wheel_LF_colider;
    [SerializeField] private WheelCollider Wheel_RF_colider;
    [SerializeField] private WheelCollider Wheel_LR_colider;
    [SerializeField] private WheelCollider Wheel_RR_colider;

    [SerializeField] private Transform Wheel_LF;
    [SerializeField] private Transform Wheel_RF;
    [SerializeField] private Transform Wheel_LR;
    [SerializeField] private Transform Wheel_RR;

    private void FixedUpdate()
    {
        GetInput();
        HandleMotor();
        HandleSteering();
        /*UpdateWheels();*/
    }


    private void GetInput()
    {
        horizontalInput = Input.GetAxis(HORIZONTAL);
        verticalInput = Input.GetAxis(VERTICAL);
        isBreaking = Input.GetKey(KeyCode.Space);
    }

    private void HandleMotor()
    {
        Wheel_LF_colider.motorTorque = verticalInput * motorForce;
        Wheel_RF_colider.motorTorque = verticalInput * motorForce;
        currentbreakForce = isBreaking ? breakForce : 0f;
        ApplyBreaking();
    }

    private void ApplyBreaking()
    {
        Wheel_LF_colider.brakeTorque = currentbreakForce;
        Wheel_RF_colider.brakeTorque = currentbreakForce;
        Wheel_LR_colider.brakeTorque = currentbreakForce;
        Wheel_RR_colider.brakeTorque = currentbreakForce;
    }

    private void HandleSteering()
    {
        currentSteerAngle = maxSteerAngle * horizontalInput;
        Wheel_LF_colider.steerAngle = currentSteerAngle;
        Wheel_RF_colider.steerAngle = currentSteerAngle;
    }
/*
    private void UpdateWheels()
    {
        UpdateSingleWheel(Wheel_LF_colider, Wheel_LF);
        UpdateSingleWheel(Wheel_RF_colider, Wheel_RF);
        UpdateSingleWheel(Wheel_LR_colider, Wheel_LR);
        UpdateSingleWheel(Wheel_RR_colider, Wheel_RR);
    }

    private void UpdateSingleWheel(WheelCollider wheelCollider, Transform wheelTransform)
    {
        Vector3 pos;
        Quaternion rot; 
        wheelCollider.GetWorldPose(out pos, out rot);
        wheelTransform.rotation = rot;
        wheelTransform.position = pos;
    }*/
}
