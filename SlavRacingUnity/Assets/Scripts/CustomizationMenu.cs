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
    public class parametreVylepsenia
    {
        private string typ;
        private float hodnota;

        public parametreVylepsenia(string typ, float hodnota)
        {
            this.typ = typ;
            this.hodnota = hodnota;
        }

        public String getAsStr()
        {
            return typ + " +" + hodnota + "%";
        }
    }
    public class vylepsenie
    {
        private string nazov;
        private byte[] img;
        private List<parametreVylepsenia> parametre;
        private string typ;
        private Material mat;
        private Mesh obj;
        public vylepsenie(string path, string typ)
        {
            this.typ = typ;

            //TextAsset txt = (TextAsset)Resources.Load(path + "/config.txt", typeof(TextAsset));
            //Debug.Log(txt.text);
            List<string> upgfile = File.ReadAllLines(Application.dataPath + "/" + path + "/config.txt").ToList();

            nazov = upgfile[0];

            upgfile.RemoveAt(0);
            parametre = new List<parametreVylepsenia>();
            if (upgfile.Count > 0)
            {
                foreach(string s in upgfile)
                {
                    parametre.Add(new parametreVylepsenia(s.Split(':')[0], float.Parse(s.Split(':')[1])));
                }
            }

            img = File.ReadAllBytes(Application.dataPath + "/" + path + "/texture.png");

            if (typ == "farba" || typ == "spoiler" || typ == "customization/felicia/")
            {
                //Debug.Log(path.Substring(10) + "/material.mat");
                mat = Resources.Load( path.Substring(10) + "/material", typeof(Material)) as Material;
            }
            else
            {
                mat = null;
            }

            if (typ == "spoiler" || typ == "vyfuk")
            {
                obj = Resources.Load(path.Substring(10) + "/object", typeof(Mesh)) as Mesh;
            }
            else
            {
                obj = null;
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

        public string getTyp()
        {
            return typ;
        }

        public Mesh GetObj()
        {
            return obj;
        }

        public String getParametre()
        {
            String output = "";
            foreach(parametreVylepsenia p in parametre)
            {
                output += p.getAsStr() + Environment.NewLine;
            }
            return output;
        }
    }

    const int velkostPosunu = 350;
    const int defposun = 75;
    public GameObject upgradesObj;
    public GameObject autoObj;
    public GameObject vyfukObj;
    public GameObject paramsObj;
    string auto = "felicia";
    //ZAKOMENTOVANE LEBO ERRORY :)
    string path = "Resources/customization/felicia/";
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

    bool loadniTuningy()//nacita vsetky tuningy do premenn�ch
    {
        string[] folders = Directory.GetDirectories(Application.dataPath + "/" + path + "vyfuky/");
        foreach(string folder in folders)
        {
            vyfuky.Add(new vylepsenie(path + "vyfuky/" + Path.GetFileName(folder), "vyfuk"));
        }

        folders = Directory.GetDirectories(Application.dataPath + "/" + path + "spoilery/");
        foreach (string folder in folders)
        {
            spoilery.Add(new vylepsenie(path + "spoilery/" + Path.GetFileName(folder), "spoiler"));
        }

        folders = Directory.GetDirectories(Application.dataPath + "/" + path + "farby/");
        foreach (string folder in folders)
        {
            Debug.Log(farby.Count);
            farby.Add(new vylepsenie(path + "farby/" + Path.GetFileName(folder) , "farba"));
        }
        Debug.Log(farby.Count);
        return true;
        
    }

    void nacitajMenu()//vybere z ktor�ho tuningu sa aktualne vyber�
    {
        foreach (Transform child in upgradesObj.transform)
        {
            Destroy(child.gameObject);
        }

        Text uText = upgradesObj.GetComponent<Text>();
        switch (selectedMenu)
        {
            case 0:
                uText.text = "Vyfuky";
                vykresliVylepsenie(vyfuky);
                break;
            case 1:
                uText.text = "Spoilery";
                vykresliVylepsenie(spoilery);
                break;
            case 2:
                uText.text = "Farby";
                vykresliVylepsenie(farby);
                break;
        }
    }

    void vykresliVylepsenie(List<vylepsenie> vylepsenia)
    {
        int posun = defposun;

        foreach (vylepsenie v in vylepsenia)
        {
            GameObject go = new GameObject(v.getNazov());//vytvor polo�ku v�fuku v UI a nastav jej parametre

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
            entry.callback.AddListener((eventData) => { 

                    if (PlayerPrefs.GetString(v.getTyp()) != v.getNazov())
                    {
                        PlayerPrefs.SetString(v.getTyp(), v.getNazov());
                        if(v.getTyp()=="farba")
                    {
                        autoObj.GetComponent<MeshRenderer>().material = v.getMaterial();
                    }
                        else if(v.getTyp() == "vyfuk")
                    {
                        vyfukObj.GetComponent<MeshFilter>().sharedMesh = v.GetObj();
                        vyfukObj.GetComponent<MeshRenderer>().material = v.getMaterial();
                    }

                    paramsObj.GetComponent<Text>().text = v.getParametre();//vypíše parametre vybraného vylepšenia
                        Debug.Log(v.getNazov());
            }
                
            });
            et.triggers.Add(entry);

            go.transform.parent = upgradesObj.transform;
            go.transform.localPosition = new Vector3(posun, -190, 0);
            go.transform.localScale = new Vector3(1, 1, 1);
            go.SetActive(true);

            posun += velkostPosunu;//aby �al�ia polo�ka bola viac vpravo
            
        }
    }

}
