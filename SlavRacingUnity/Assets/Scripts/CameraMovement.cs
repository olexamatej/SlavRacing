using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    public Transform CarTransform;
    private Vector3 _cameraOffset;

    [Range(0.01f, 1.0f)]

    public float SmoothFactor = 0.125f;

    public bool LookAtCar = false;

    public bool RotateAroundCar = false;

    public float RotationSpeed = 2.0f;

    public GameObject Settings;
    
    void Start()
    {
        _cameraOffset = transform.position - CarTransform.position;
    }

    void Update()
    {
        if(Input.GetMouseButtonDown(0) && RotateAroundCar==false && Settings.active != true)
        {
            RotateAroundCar = true;
        }

        if (Input.GetMouseButtonUp(0) && RotateAroundCar == true)
        {
            RotateAroundCar = false;
        }

        NastavKameru();
    }

    void NastavKameru()
    {
        if (RotateAroundCar)
        {
            Quaternion carTurnAngle = Quaternion.AngleAxis(Input.GetAxis("Mouse X") * RotationSpeed, Vector3.up);
            _cameraOffset = carTurnAngle * _cameraOffset;
        }

        Vector3 newPos = CarTransform.position + _cameraOffset;

        transform.position = Vector3.Slerp(transform.position, newPos, SmoothFactor);

        if (LookAtCar || RotateAroundCar)
        {
            transform.LookAt(CarTransform);
        }
    }
}
