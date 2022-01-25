using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UI;
using LootLocker.Requests;

public class LeadboardLoad : MonoBehaviour
{
    public string ConnectionString;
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
                Debug.Log("Success");
            }
            else
            {
                Debug.Log("Failed");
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
                  Debug.Log("Success2");
              }
              else
              {
                  Debug.Log("Failed2");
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
                    LText.GetComponent<Text>().text += scores[i].rank + ".   " + scores[i].member_id + "   " + (scores[i].score-(scores[i].score % 60))/60 + ":" + scores[i].score % 60 + Environment.NewLine ;
            }
            }
            else
            {
                Debug.Log("Failed write");
            }
        });
    }
}
