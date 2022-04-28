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
        private GameObject obj;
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

            if (typ == "farba")
            {
                //Debug.Log(path.Substring(10) + "/material");
                mat = Resources.Load( path.Substring(10) + "/material", typeof(Material)) as Material;
            }
            else
            {
                mat = null;
            }

            if (typ == "spoiler" || typ == "vyfuk")
            {
                obj = Resources.Load(path.Substring(10) + "/object", typeof(GameObject)) as GameObject;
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

        public GameObject GetObj()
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
    public GameObject mainauto;
    private GameObject autoObj;
    private GameObject vyfukObj;
    private GameObject spoilerObj;
    public GameObject paramsObj;
    public GameObject SelectedObjBorder;
    public GameObject nazovAutaUI;
    List<string> auta;
    string auto;
    string path;
    List<vylepsenie> vyfuky = new List<vylepsenie>();
    List<vylepsenie> spoilery = new List<vylepsenie>();
    List<vylepsenie> farby = new List<vylepsenie>();
    int selectedMenu = 2;

    void Start()
    {
        //PlayerPrefs.SetString("auto", "Lada Niva");//docasne riesenie nech necrashne
        if (loadniAuta())
        {
            auto = PlayerPrefs.GetString("auto");
            path = "Resources/customization/" + auto + "/";
            nazovAutaUI.GetComponent<Text>().text = auto;

            vykresliAuto();

        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            if(selectedMenu<2)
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
    bool loadniAuta()
    {
        auta = new List<string>();
        
        foreach (string auto in Directory.GetDirectories(Application.dataPath + "/Resources/customization/"))
        {

            Debug.Log(Path.GetFileName(auto));
            auta.Add(Path.GetFileName(auto));
        }
        return true;
    }

    bool loadniTuningy()//nacita vsetky tuningy do premenn�ch
    {
        vyfuky.Clear();
        farby.Clear();
        spoilery.Clear();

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
            //Debug.Log(farby.Count);
            farby.Add(new vylepsenie(path + "farby/" + Path.GetFileName(folder) , "farba"));
        }
        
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

            //NewImage.color = new Color(255,255,255,50);

            EventTrigger et = go.AddComponent<EventTrigger>();
            EventTrigger.Entry entry = new EventTrigger.Entry();
            entry.eventID = EventTriggerType.PointerClick;

            go.transform.parent = upgradesObj.transform;
            go.transform.localPosition = new Vector3(posun, -190, 0);
            go.transform.localScale = new Vector3(1, 1, 1);


            entry.callback.AddListener((eventData) => {

                if (PlayerPrefs.GetString(PlayerPrefs.GetString("auto") + v.getTyp()) != v.getNazov())
                {
                    SelectedObjBorder.transform.position = go.transform.position;//nastavý border na vybraný upgrade
                    PlayerPrefs.SetString(PlayerPrefs.GetString("auto") + v.getTyp(), v.getNazov());
                    PlayerPrefs.Save();

                    if(v.getTyp()=="farba")
                    {
                            autoObj.GetComponent<MeshRenderer>().material = v.getMaterial();
                    }
                    else if(v.getTyp() == "vyfuk")
                    {
                        foreach (Transform child in vyfukObj.transform)
                        {
                            Destroy(child.gameObject);
                        }

                        GameObject vyf = Instantiate(v.GetObj(), vyfukObj.transform);
                        vyf.transform.localPosition = new Vector3(0, 0, 0);
                        
                     }
                    else if (v.getTyp() == "spoiler")
                    {
                        foreach (Transform child in spoilerObj.transform)
                        {
                            Destroy(child.gameObject);
                        }

                        GameObject spo = Instantiate(v.GetObj(), spoilerObj.transform);
                        spo.transform.localPosition = new Vector3(0, 0, 0);
                    }
                        paramsObj.GetComponent<Text>().text = v.getParametre();//vypíše parametre vybraného vylepšenia
                        Debug.Log(v.getNazov());
                }
                
            });
            et.triggers.Add(entry);

            
            go.SetActive(true);


            if(PlayerPrefs.GetString(PlayerPrefs.GetString("auto") + v.getTyp())==v.getNazov())
            {
                SelectedObjBorder.transform.position = go.transform.position;                
            }
            
            

            posun += velkostPosunu;//aby �al�ia polo�ka bola viac vpravo
            
        }
    }
    
    void vykresliAuto()
    {
        foreach (Transform child in mainauto.transform)
        {
            DestroyImmediate(child.gameObject);
        }

        GameObject autovMape = Instantiate(Resources.Load(path.Substring(10) + "pref", typeof(GameObject)) as GameObject, mainauto.transform);
        autovMape.transform.localPosition = new Vector3(0, 0, 0);
        autovMape.transform.localScale = new Vector3(25, 25, 25);
        autovMape.GetComponent<Rigidbody>().useGravity = false;//naj neleti do voidu

        autoObj = GameObject.FindGameObjectWithTag("autoObj");
        vyfukObj = GameObject.FindGameObjectWithTag("vyfukObj");
        spoilerObj = GameObject.FindGameObjectWithTag("spoilerObj");


        if (loadniTuningy())
        {
            nacitajMenu();
        }

        nacitaUpdatyPreAktualneAuto();
    }

    public void dalsieAuto()
    {
        

        if(auta.IndexOf(auto)+1<auta.Count())
        {
            auto = auta[auta.IndexOf(auto) + 1];
            PlayerPrefs.SetString("auto", auto);
            PlayerPrefs.Save();
            path = "Resources/customization/" + auto + "/";
            Debug.Log("dalsie auto");
            Debug.Log(path);
            nazovAutaUI.GetComponent<Text>().text = auto;
            //Debug.Log(auto);
            vykresliAuto();
        }
    }

    public void predchadzajuceAuto()
    {
        if (auta.IndexOf(auto) > 0)
        {
            auto = auta[auta.IndexOf(auto) - 1];
            PlayerPrefs.SetString("auto", auto);
            PlayerPrefs.Save();
            path = "Resources/customization/" + auto + "/";
            nazovAutaUI.GetComponent<Text>().text = auto;
            //Debug.Log(auto);
            vykresliAuto();
        }
    }

    void nacitaUpdatyPreAktualneAuto()
    {
            foreach(vylepsenie v in vyfuky)
            {
                if(PlayerPrefs.GetString(PlayerPrefs.GetString("auto") + v.getTyp()) == v.getNazov())
                {
                    GameObject vyf = Instantiate(v.GetObj(), vyfukObj.transform);
                    vyf.transform.localPosition = new Vector3(0, 0, 0);
                }
            }

        foreach (vylepsenie v in spoilery)
        {
            if (PlayerPrefs.GetString(PlayerPrefs.GetString("auto") + v.getTyp()) == v.getNazov())
            {
                GameObject spo = Instantiate(v.GetObj(), spoilerObj.transform);
                spo.transform.localPosition = new Vector3(0, 0, 0);
            }
        }

        foreach (vylepsenie v in farby)
        {
            if (PlayerPrefs.GetString(PlayerPrefs.GetString("auto") + v.getTyp()) == v.getNazov())
            {
                autoObj.GetComponent<MeshRenderer>().material = v.getMaterial();
            }
        }
        
        
    }
}
