using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public TextMeshProUGUI countdownText;
    public TextMeshProUGUI timerText;
    
    public float timeRemaining = 3.0f;
    public Rigidbody player;
    private bool isTimeCounting = false;
    private double timeCount = 0;
    
    [SerializeField] private GameObject EndScreen;


    private TimeSpan ts = new TimeSpan();
   
    
    void Awake()
    {
        timerText.text = "";
    }
    void FixedUpdate()
    {
        Countdown();
    }

    void Countdown()
    {
        if (timeRemaining >= 0)
        {
            isTimeCounting = false;
            timeRemaining -= Time.deltaTime;
            countdownText.text = timeRemaining.ToString("0");
            player.constraints = RigidbodyConstraints.FreezePosition;
        }
        else
        {
            player.constraints = RigidbodyConstraints.None;
            countdownText.text = "";
            isTimeCounting = true;
            TimeCount();
        }
    }

    private void TimeCount()
    {
        if (EndScreen.activeSelf)
        { 
            
        }
        else{
            timeCount += Time.deltaTime;
            ts = TimeSpan.FromSeconds(timeCount);
            timerText.text = string.Format("{0:00}:{1:00}:{2:000}", (int) ts.TotalMinutes, (int) ts.Seconds, (int) ts.Milliseconds);
        }
    }

}

