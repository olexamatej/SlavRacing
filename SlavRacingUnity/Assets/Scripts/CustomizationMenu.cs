using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Linq;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;

public class CustomizationMenu : MonoBehaviour
{
    public class vyfuk
    {
        private string nazov;
        private byte[] img;
        public vyfuk(string path)
        {
            List<string> vyfukfile = File.ReadAllLines(path + "/config.txt").ToList();
            nazov = vyfukfile[0];
            img = File.ReadAllBytes(path + "/vyfuk.png");
        }

        public string getNazov()
        {
            return nazov;
        }

        public byte[] getImg()
        {
            return img;
        }
    }


    public GameObject upgrades;
    string auto = "felicia";
    //ZAKOMENTOVANE LEBO ERRORY :)
    string path = Directory.GetCurrentDirectory() + "/Assets/Gamefolders/customization/felicia/";
    List<vyfuk> vyfuky = new List<vyfuk>();
    int selectedMenu = 0;

    void Start()
    {
        Debug.Log("ide to vobec ?");
        if (loadniTuningy())
        {
            Debug.Log("Loadnute vyfuky");
            Debug.Log(vyfuky.Count);
            nacitajMenu();
        }
    }
 
    
    bool loadniTuningy()//nacita vsetky tuningy do premenných
    {
        string[] folders = Directory.GetDirectories(path + "vyfuky/");

        foreach(string folder in folders)
        {
            vyfuky.Add(new vyfuk(folder));
        }

        return true;
    }

    void nacitajMenu()//vybere z ktorého tuningu sa aktualne vyberá
    {



        switch(selectedMenu)
        {
            case 0:
                nacitajVyfuky();
                break;
            case 1:
                nacitajSpoilery();
                break;
            case 2:
                nacitajFarby();
                break;
        }
    }

    void nacitajVyfuky()
    {
        upgrades.name = "Vyfuky";

        const int velkostPosunu = 350;
        int posun = 75;

        foreach(vyfuk v in vyfuky)
        {
            GameObject go = new GameObject(v.getNazov());//vytvor položku výfuku v UI a nastav jej parametre

            go.AddComponent<CanvasRenderer>();

            RectTransform rc = go.AddComponent<RectTransform>();
            rc.sizeDelta = new Vector2(300,200);

            RawImage NewImage = go.AddComponent<RawImage>();
            Texture2D texture = new Texture2D(300, 200);
            texture.LoadImage(v.getImg());
            texture.name = "texture";
            NewImage.texture = texture;

            EventTrigger et = go.AddComponent<EventTrigger>();
            EventTrigger.Entry entry = new EventTrigger.Entry();
            entry.eventID = EventTriggerType.PointerClick;
            entry.callback.AddListener((eventData) => { clickEvent(v.getNazov()); });
            et.triggers.Add(entry);

            go.transform.parent = upgrades.transform;
            go.transform.localPosition = new Vector3(posun, -190, 0);
            go.transform.localScale = new Vector3(1, 1, 1);
            go.SetActive(true);

            posun += velkostPosunu;//aby ïalšia položka bola viac vpravo
            

        }
    }

    void nacitajSpoilery()
    {

    }

    void nacitajFarby()
    {

    }

    void clickEvent(string msg)
    {
        Debug.Log(msg);
    }
}
