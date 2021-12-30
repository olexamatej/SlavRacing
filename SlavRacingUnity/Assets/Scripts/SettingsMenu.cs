using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;


public class SettingsMenu : MonoBehaviour
{
    public GameObject Settings;

    void Start()
    {
        Settings.SetActive(false);
    }

    void Update()
    {
        // Vypne settings ked stlacime esc
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Settings.SetActive(false);
        }
    }
}
