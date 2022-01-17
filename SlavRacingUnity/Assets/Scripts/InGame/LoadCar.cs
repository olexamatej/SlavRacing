using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadCar : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject carObj;
    void Start()
    {
        string path = "customization/" + PlayerPrefs.GetString("auto");
        GameObject autovMape = Instantiate(Resources.Load(path + "/pref", typeof(GameObject)) as GameObject, carObj.transform);
        autovMape.transform.localPosition = new Vector3(0, (float)-0.8, 0);
        autovMape.transform.localRotation = new Quaternion(0,0,0,0); 
        autovMape.transform.localScale = new Vector3(1, 1, 1);

        Debug.Log(path + "/farby/" + PlayerPrefs.GetString(PlayerPrefs.GetString("auto") + "farba") + "/material");

        GameObject car = GameObject.FindGameObjectWithTag("autoObj");
        car.GetComponent<MeshRenderer>().material = Resources.Load(path + "/farby/" + PlayerPrefs.GetString(PlayerPrefs.GetString("auto")+"farba")  + "/material", typeof(Material)) as Material;
        

        GameObject vyf = Instantiate(Resources.Load(path + "/vyfuky/" + PlayerPrefs.GetString(PlayerPrefs.GetString("auto") + "vyfuk") + "/object", typeof(GameObject)) as GameObject, GameObject.FindGameObjectWithTag("vyfukObj").transform);
        vyf.transform.localPosition = new Vector3(0, 0, 0);


        GameObject spo = Instantiate(Resources.Load(path + "/spoilery/" + PlayerPrefs.GetString(PlayerPrefs.GetString("auto") + "spoiler") + "/object", typeof(GameObject)) as GameObject, GameObject.FindGameObjectWithTag("spoilerObj").transform);
        spo.transform.localPosition = new Vector3(0, 0, 0);

    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
