using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UI;
using LootLocker.Requests;

public class LeadboardLoad : MonoBehaviour
{
    public GameObject LeaderBoardText;
    public int ID;
    private int pocetHracovNaVypis = 10;

    void Start()
    {
        VykresliLeadBoard();
    }

    public void VykresliLeadBoard()
    {
        LeaderBoardText.GetComponent<Text>().text = "";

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

        //SubmitScore();
        ShowScores(LeaderBoardText);
    }

    public void SubmitScore(int score)
    {
        LootLockerSDKManager.SubmitScore(PlayerPrefs.GetString("username"), score, ID, (response) =>
          {
              if (response.success)
              {
                  //Debug.Log("Success2");
              }
              else
              {
                  //Debug.Log("Failed2");
              }
          });
    }

    public void ShowScores(GameObject LText)
    {
        LootLockerSDKManager.GetScoreList(ID, pocetHracovNaVypis, (response) =>
        {
        if (response.success)
        {
            LootLockerLeaderboardMember[] scores = response.items;

            for (int i = 0; i < scores.Length; i++)
            {
                    TimeSpan ts = TimeSpan.FromSeconds((double)scores[i].score/1000);
                    LText.GetComponent<Text>().text += scores[i].rank + ".   " + scores[i].member_id + "   " + ts.Minutes + ":" + ts.Seconds + ":" + ts.Milliseconds + Environment.NewLine ;
            }
            }
            else
            {
                //Debug.Log("Failed write");
            }
        });
    }
}
