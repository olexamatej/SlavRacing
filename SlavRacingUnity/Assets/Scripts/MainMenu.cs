using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject CustomizationMenu;
    public GameObject LevelManager;
    public GameObject LeadBoard;
    
    void Start()
    {
        CustomizationMenu.SetActive(false);
        LevelManager.SetActive(false);
        LeadBoard.SetActive(false);
        Cursor.visible = true;
    }
    public void PlayGame()
    {
    }
    
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("fajront");
    }
}
