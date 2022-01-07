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
    public class vylepsenie
    {
        private string nazov;
        private byte[] img;
        private Material mat;
        public vylepsenie(string path)
        {
            List<string> vyfukfile = File.ReadAllLines(path + "/config.txt").ToList();
            nazov = vyfukfile[0];
            img = File.ReadAllBytes(path + "/vylepsenie.png");
            if (path.Contains("farba"))
            {
                mat = Resources.Load(vyfukfile[1] , typeof(Material)) as Material;
            }
            
            
        }

        public string getNazov()
        {
            return nazov;
        }

        public byte[] getImg()
        {
            return img;
        }

        public Material getMaterial()
        {
            return mat;
        }
    }

    const int velkostPosunu = 350;
    const int defposun = 75;
    public GameObject upgrades;
    public GameObject autoObj;
    string auto = "felicia";
    //ZAKOMENTOVANE LEBO ERRORY :)
    string path = Directory.GetCurrentDirectory() + "/Assets/Gamefolders/customization/felicia/";
    List<vylepsenie> vyfuky = new List<vylepsenie>();
    List<vylepsenie> spoilery = new List<vylepsenie>();
    List<vylepsenie> farby = new List<vylepsenie>();
    int selectedMenu = 2;

    void Start()
    {
        Debug.Log("ide to vobec ?");
        if (loadniTuningy())
        {
            /*Debug.Log("Loadnute vyfuky");
            Debug.Log(vyfuky.Count);*/
            nacitajMenu();
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            if(selectedMenu<3)
            {
                selectedMenu++;
                nacitajMenu();
            }
        }
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            if (selectedMenu > 0)
            {
                selectedMenu--;
                nacitajMenu();
            }
        }
    }

    bool loadniTuningy()//nacita vsetky tuningy do premenných
    {
        string[] folders = Directory.GetDirectories(path + "vyfuky/");
        foreach(string folder in folders)
        {
            vyfuky.Add(new vylepsenie(folder));
        }

        folders = Directory.GetDirectories(path + "spoilery/");
        foreach (string folder in folders)
        {
            spoilery.Add(new vylepsenie(folder));
        }

        folders = Directory.GetDirectories(path + "farby/");
        foreach (string folder in folders)
        {
            Debug.Log(farby.Count);
            farby.Add(new vylepsenie(folder));
        }
        Debug.Log(farby.Count);
        return true;
        
    }

    void nacitajMenu()//vybere z ktorého tuningu sa aktualne vyberá
    {
        foreach (Transform child in upgrades.transform)
        {
            Destroy(child.gameObject);
        }

        switch (selectedMenu)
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

        int posun = defposun;

        foreach (vylepsenie v in vyfuky)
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
            entry.callback.AddListener((eventData) => { clickVyfuk(v); });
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
        upgrades.name = "Farby";

        int posun = defposun;

        foreach (vylepsenie v in farby)
        {
            GameObject go = new GameObject(v.getNazov());//vytvor položku výfuku v UI a nastav jej parametre

            go.AddComponent<CanvasRenderer>();

            RectTransform rc = go.AddComponent<RectTransform>();
            rc.sizeDelta = new Vector2(300, 200);

            RawImage NewImage = go.AddComponent<RawImage>();
            Texture2D texture = new Texture2D(300, 200);
            texture.LoadImage(v.getImg());
            texture.name = "texture";
            NewImage.texture = texture;

            EventTrigger et = go.AddComponent<EventTrigger>();
            EventTrigger.Entry entry = new EventTrigger.Entry();
            entry.eventID = EventTriggerType.PointerClick;
            entry.callback.AddListener((eventData) => { clickFarba(v); });
            et.triggers.Add(entry);

            go.transform.parent = upgrades.transform;
            go.transform.localPosition = new Vector3(posun, -190, 0);
            go.transform.localScale = new Vector3(1, 1, 1);
            go.SetActive(true);

            posun += velkostPosunu;//aby ïalšia položka bola viac vpravo


        }
    }

    void clickVyfuk(vylepsenie v)
    {
        if (PlayerPrefs.GetString("vyfuk") != v.getNazov())
        {
            PlayerPrefs.SetString("vyfuk", v.getNazov());
            Debug.Log(v.getNazov());
        }       
    }

    void clickSpoiler(vylepsenie v)
    {
        if (PlayerPrefs.GetString("spoiler") != v.getNazov())
        {
            PlayerPrefs.SetString("spoiler", v.getNazov());
            Debug.Log(v.getNazov());
        }
    }

    void clickFarba(vylepsenie v)
    {
        if (PlayerPrefs.GetString("farba") != v.getNazov())
        {
            PlayerPrefs.SetString("farba", v.getNazov());
            autoObj.GetComponent<MeshRenderer>().material = v.getMaterial();
            Debug.Log(v.getNazov());
        }
    }
}
