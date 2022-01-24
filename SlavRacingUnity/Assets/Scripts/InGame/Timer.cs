using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public TextMeshProUGUI timer;

    public float timeRemaining = 3.0f;
    public Rigidbody player;

    void Start()
    {
      
    }
    void FixedUpdate()
    {
        Countdown();
    }

    void Countdown()
    {
        if (timeRemaining >= 0)
        {
            timeRemaining -= Time.deltaTime;
            timer.text = timeRemaining.ToString("0");
            player.constraints = RigidbodyConstraints.FreezePosition;

        }
        else
        {
            player.constraints = RigidbodyConstraints.None;
            timer.text = "";
        }
    }
}
