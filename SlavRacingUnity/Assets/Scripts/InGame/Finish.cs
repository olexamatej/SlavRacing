using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Finish : MonoBehaviour
{
    public GameObject endScreen;
    
    
    private void Awake()
    {
        endScreen.SetActive(false);
        
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Endeslus");
        endScreen.SetActive(true);
        Cursor.visible = true;
    }
}
