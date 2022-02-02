using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SetDefaultValues : MonoBehaviour
{
    // Start is called before the first frame update
    void Awake()
    {
        if (!PlayerPrefs.HasKey("FirstTimeCheck"))
        {
            PlayerPrefs.SetInt("FirstTimeCheck", 1);

            PlayerPrefs.SetString("username", "Player");
            PlayerPrefs.SetString("auto", "�koda 100");

            foreach (string auto in Directory.GetDirectories(Application.dataPath + "/Resources/customization/"))
            {
                PlayerPrefs.SetString(Path.GetFileName(auto) + "vyfuk", "vyfuk1");
                PlayerPrefs.SetString(Path.GetFileName(auto) + "spoiler", "spoiler1");
                PlayerPrefs.SetString(Path.GetFileName(auto) + "farba", "farba1");
            }

            PlayerPrefs.Save();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
