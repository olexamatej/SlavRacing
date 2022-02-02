using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SetUsername : MonoBehaviour
{
    public GameObject username;
    public TMP_InputField usernameText;
    
    void Awake()
    {
        if (PlayerPrefs.GetString("username") == "Player")
        {
            username.SetActive(true);
        }
        else
        {
            username.SetActive(false);
        }
    }

    // Update is called once per frame

    public void SaveName()
    {
        PlayerPrefs.SetString("username", usernameText.text);
    }
}
