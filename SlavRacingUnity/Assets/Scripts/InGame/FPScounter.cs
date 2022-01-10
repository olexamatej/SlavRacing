using System.Collections;
using System.Collections.Generic;
using TMPro;
using TMPro.SpriteAssetUtilities;
using UnityEngine;
using UnityEngine.UI;

//Pri zjednoduseni sa FPS aktualizuje kazdy frame (v mojom pripade 300x za sekundu) takze som to musel takymto sposobom spomalit
public class FPScounter : MonoBehaviour
{
    private int frameCount = 0;                
    private float timeCount = 0.0f;
    private float refreshTime = 0.1f;
    
    public TextMeshProUGUI fpsDisplay;
    public Toggle fpsToggle;
    
    public void ActivateFPS(bool activation)
    {
        fpsToggle.isOn = activation;
        PlayerPrefs.SetInt("fpsCounter", activation? 1 : 0);
    }
    
    void Start()
    {
        fpsToggle.isOn = (PlayerPrefs.GetInt("fpsCounter") == 1);
        
        
    }
    
    void Update()
    {   
       if(fpsToggle.isOn == true){
            //kontroluje cas a refreshtime, pripocitava cas a frames
            if (timeCount < refreshTime)
            {
                timeCount += Time.deltaTime;
                frameCount++;
            }
            //vypocita momentalne FPS, zapise a zresetuje premenne
            else
            {
                float lastFramerate = frameCount / timeCount;
                frameCount = 0;
                timeCount = 0.0f;
                fpsDisplay.text = lastFramerate.ToString("000");  //FORMAT JE NA 3 DECIMALNE CISLA, V PRIPADE INEHO FORMATU KLUDNE VYMENIT
            }
       }
       else
       {
           fpsDisplay.text = "";
       } 
    }
}
