using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenu;
    public static bool isPaused;
    public GameObject UI;
    
    void Start()
    {
        pauseMenu.SetActive(false);
        Debug.Log("nazov sceny: ");
        Debug.Log(SceneManager.GetActiveScene());
    }

    void Awake()
    {
        ResumeGame();
    }
    void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log("XDD");
            if (isPaused)
            {
                ResumeGame();

            }
            else
            {
                PauseGame();

            }
        }
    }

    public void PauseGame()
    {
        pauseMenu.SetActive(true);
        UI.SetActive(false);
        Time.timeScale = 0f;
        isPaused = true;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        
        UI.SetActive(true);
        Time.timeScale = 1f;
        isPaused = false;
        Cursor.visible = false;
        pauseMenu.SetActive(false);
        
        
    }

    public void LoadMenu()
    {
        SceneManager.LoadScene("MainMenu");
        
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("fajront");
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
