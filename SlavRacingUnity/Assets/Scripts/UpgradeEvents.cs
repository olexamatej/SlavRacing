using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UpgradeEvents : MonoBehaviour
{
    public RawImage rawImage;
    // Start is called before the first frame update
    void Start()
    {
        rawImage.GetComponent<Animator>().Play("mLeave");
    }

   public void onPointerEnter(PointerEventData eventData)
    {
        rawImage.GetComponent<Animator>().Play("mEnter");
    }

    public void onPointerLeave(PointerEventData eventData)
    {
        rawImage.GetComponent<Animator>().Play("mLeave");
    }
}
