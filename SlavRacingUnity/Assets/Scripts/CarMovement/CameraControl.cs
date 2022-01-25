using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


//ZATIAL NERFUNKCNE, POUZIVAT CameraFollow zatial
public class CameraControl : MonoBehaviour
{
   [SerializeField] GameObject Player;
   private Controller RR;
   [SerializeField] GameObject cameraConstraint;
   [SerializeField] GameObject cameraLook;

   public float speed;
   void Awake()
   {
      
     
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