using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UI;
using LootLocker.Requests;
using TMPro;

public class LeadboardLoad : MonoBehaviour
{
    public int[] leaderboardIds;
    public string[] leaderboardNames;

    public TMP_Text tittle;
    public TMP_Text no;
    public TMP_Text username;
    public TMP_Text car;
    public TMP_Text time;

    private int ActualLbIndex = 0;
    private int pocetHracovNaVypis = 10;

    void Start()
    {

        LootLockerSDKManager.StartGuestSession((response) =>
        {
            if (response.success)
            {
                //Debug.Log("Success");
            }
            else
            {
                //Debug.Log("Failed");
            }
        });


        if (leaderboardIds.Length != leaderboardNames.Length)
        {
            Debug.LogError("Leaderboard items are not same!");
        }
        else
        {

        }
        if(leaderboardIds.Length>0)
        {
            ActualLbIndex = 0;
            VykresliLeadBoard();
        }
    }

    public void VykresliLeadBoard()
    {
        tittle.text = leaderboardNames[ActualLbIndex];
        no.text = "No." +Environment.NewLine;
        username.text = "Username" + Environment.NewLine;
        car.text = "Car" + Environment.NewLine;
        time.text = "Time" + Environment.NewLine;

        /*LootLockerSDKManager.StartGuestSession((response) =>
        {
            if (response.success)
            {
                //Debug.Log("Success");
            }
            else
            {
                //Debug.Log("Failed");
            }
        });*/

        //SubmitScore();

        LootLockerSDKManager.GetScoreList(leaderboardIds[ActualLbIndex], pocetHracovNaVypis, (response) =>
        {
            if (response.success)
            {
                LootLockerLeaderboardMember[] scores = response.items;

                for (int i = 0; i < scores.Length; i++)
                {
                    TimeSpan ts = TimeSpan.FromSeconds((double)scores[i].score / 1000);
                    no.text += scores[i].rank + "." + Environment.NewLine;
                    username.text += scores[i].member_id.Split('-')[0] + Environment.NewLine;
                    car.text += scores[i].member_id.Split('-')[1] + Environment.NewLine;
                    time.text += ts.Minutes + ":" + ts.Seconds + ":" + ts.Milliseconds + Environment.NewLine;
                }
            }
            else
            {
                Debug.LogError("Failed read from database:" + response.Error);
            }
        });

    }
    public void nextLb()
    {
        if (ActualLbIndex < leaderboardIds.Length-1)
        {
            ActualLbIndex++;
            VykresliLeadBoard();
        }
    }
    public void previousLb()
    {
        if (ActualLbIndex > 0 && ActualLbIndex < leaderboardIds.Length)
        {
            ActualLbIndex--;
            VykresliLeadBoard();
        }
    }

    public void SubmitScore(int score,int leaderboardId)
    {
        LootLockerSDKManager.SubmitScore(PlayerPrefs.GetString("username") + "-" + PlayerPrefs.GetString("auto"), score, leaderboardId, (response) =>
          {
              if (response.success)
              {
                  //Debug.Log("Success2");
              }
              else
              {
                  Debug.LogError("Failed to write to database.");
              }
          });
    }

}
