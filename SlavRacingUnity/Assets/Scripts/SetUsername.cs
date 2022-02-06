using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SetUsername : MonoBehaviour
{
    public GameObject username;
    public TMP_InputField usernameText;
    public SettingsMenu SM;

    void Start()
    {
        if (PlayerPrefs.GetString("username") == "Player" || SM.isActiveAndEnabled )
        {
            username.SetActive(false);
        }
        else
        {
            username.SetActive(true);
        }

        usernameText.text = PlayerPrefs.GetString("username");
        
        Debug.Log(PlayerPrefs.GetString("username"));
    }

    // Update is called once per frame

    public void SaveName()
    {
        if(usernameText.text != ""){
            PlayerPrefs.SetString("username", usernameText.text);
            if (SM.isActiveAndEnabled == false)
            {
                username.SetActive(false);
            }}
    }
}
