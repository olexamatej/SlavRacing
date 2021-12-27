using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Linq;


public class CustomizationMenu : MonoBehaviour
{
    public class vyfuk
    {


        public vyfuk(string path)
        {
            //List<string> vyfukfile = File.ReadAllLines(path).ToList();
        }
    }


    string auto = "felicia";
    //ZAKOMENTOVANE LEBO ERRORY :)
    string path/* = Application.dataPath + "/Gamefolders/customization/" + auto + "/"*/;
    List<vyfuk> vyfuky = new List<vyfuk>();
    int selectedMenu = 0;

    void Start()
    {
        if(loadniTuningy())
        {
            nacitajMenu();
        }
    }
 
    
    bool loadniTuningy()//nacita vsetky tuningy do premenných
    {
        string[] files = Directory.GetDirectories(path + "vyfuky/");

        foreach(string file in files)
        {
            vyfuky.Add(new vyfuk(file));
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

    }

    void nacitajSpoilery()
    {

    }

    void nacitajFarby()
    {

    }
}
