using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design.Serialization;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingScreenControl : MonoBehaviour
{
   public Slider progessBar;
   public GameObject Notification;
   private AsyncOperation async;

   
   
   public void Start()
   {
      Notification.SetActive(false);
      StartCoroutine(LoadingScreen());
   }

   IEnumerator LoadingScreen()
   {
      AsyncOperation loading = SceneManager.LoadSceneAsync((LoadingData.sceneToLoad));
      loading.allowSceneActivation = false;

      while (loading.isDone == false)
      {
         progessBar.value = loading.progress;

         if(loading.progress >= 0.9f)
         {
            Notification.SetActive(true);
            if(Input.GetKeyDown(KeyCode.Space))
            {
               loading.allowSceneActivation = true;
               
            }
         }

         yield return null;
      }
   }

}
