using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;


public class SettingsMenu : MonoBehaviour
{
    public GameObject Settings;

    public Dropdown Graphics;
    public Toggle FullScreenToggle;
    
    void Start()
    {
        Settings.SetActive(false);
        FullScreenToggle.isOn = (PlayerPrefs.GetInt("fullscreen") == 1);
        Debug.Log("bruh");
        Debug.Log(PlayerPrefs.GetInt("fullscreen") == 1);
    }

    void Update()
    {
        // Vypne settings ked stlacime esc
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Settings.SetActive(false);
        }
    }
    
    public void SetFullScreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
        Debug.Log(isFullscreen);
        PlayerPrefs.SetInt("fullscreen", isFullscreen? 1 : 0);
    }

    public void setQuality(int qualityIndex)
    {
        QualitySettings.SetQualityLevel(qualityIndex);
    }
    
    
    
}
