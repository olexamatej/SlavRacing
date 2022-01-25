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

    void Start()
    {
        VykresliLeadBoard();
    }

    public void VykresliLeadBoard()
    {
        LeaderBoardText.GetComponent<Text>().text = "";

        LootLockerSDKManager.StartSession("Player", (response) =>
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

    }
}
