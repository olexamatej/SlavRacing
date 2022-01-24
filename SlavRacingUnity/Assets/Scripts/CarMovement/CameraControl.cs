using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraControl : MonoBehaviour
{
   private GameObject Player;
   private Controller RR;
   private GameObject cameraConstraint;
   private GameObject cameraLook;
   public float speed;
   private void Awake()
   {
      Player = GameObject.FindGameObjectWithTag("Car");
      cameraConstraint = Player.transform.Find("camera constraint").gameObject;
      cameraLook = Player.transform.Find("cameraLook").gameObject;
      RR = Player.GetComponent <Controller>();
   }

   private void FixedUpdate()
   {
      follow();
      speed = (RR.KMH >= 50) ? 20 : RR.KMH / 4;
   }

   private void follow()
   {
      gameObject.transform.position =
         Vector3.Lerp(transform.position, cameraConstraint.transform.position, Time.deltaTime * speed);
      gameObject.transform.LookAt(cameraLook.gameObject.transform.position);
   }
}