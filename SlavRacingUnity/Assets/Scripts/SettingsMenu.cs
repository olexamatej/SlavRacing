using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class SettingsMenu : MonoBehaviour
{
    public GameObject Settings;

    public TMP_Dropdown Graphics;
    public Toggle FullScreenToggle;
    
    void Start()
    {

        Settings.SetActive(false);
        Debug.Log("bruh");
        Debug.Log(PlayerPrefs.GetInt("fullscreen") == 1);
        FullScreenToggle.isOn = (PlayerPrefs.GetInt("fullscreen") == 1);
        SetQuality(PlayerPrefs.GetInt("qualityLevel"));
        Graphics.value = PlayerPrefs.GetInt("qualityLevel");
    }

    void Update()
    {
        // Vypne settings ked stlacime esc
        if (Input.GetKeyDown(KeyCode.Escape) && SceneManager.GetActiveScene().name != "MainMenu")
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

    public void SetQuality(int qualityIndex)
    {
        QualitySettings.SetQualityLevel(qualityIndex);
        PlayerPrefs.SetInt("qualityLevel",qualityIndex);
    }
    
    
    
}
