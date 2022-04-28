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
    private Rigidbody player;
    private bool isTimeCounting = false;
    private double timeCount = 0;
    private bool hra = true;
    
    [SerializeField] private GameObject EndScreen;


    private TimeSpan ts = new TimeSpan();
   
    
    void Start()
    {
        timerText.text = "";
        
    }
    void FixedUpdate()
    {
        Countdown();
    }

    void Countdown()
    {
        player = GameObject.FindGameObjectWithTag("autoObj").transform.parent.gameObject.GetComponent<Rigidbody>();//chujove riešenie
        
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
            if(hra==true)
            {
                hra = false;
                LeadboardLoad ld = new LeadboardLoad();
                ld.SubmitScore((int)(timeCount*1000),1374);
            }
        }
        else{
            timeCount += Time.deltaTime;
            ts = TimeSpan.FromSeconds(timeCount);
            timerText.text = string.Format("{0:00}:{1:00}:{2:000}", (int) ts.TotalMinutes, (int) ts.Seconds, (int) ts.Milliseconds);
        }
    }

}

