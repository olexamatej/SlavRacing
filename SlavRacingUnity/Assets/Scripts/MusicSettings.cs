using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

//Nedokazem prist na to ako by som mohol public access modifiers zmenit na privatne alebo ine,
//Neviem ci by to malo nejaky dopad na nieco, ale bolo by to cool

//NOTE: Funkcia ktora zistuje meno funkcie je neskutocne pomala, nepouzivat

public class MusicSettings : MonoBehaviour
{
    [SerializeField] private AudioMixer MainAudioMixer;

    void Start()
    {
        
    }
    
    public void SetMasterVolume(float sliderValue)
    {
        MainAudioMixer.SetFloat("masterVolume", DBconvert(sliderValue)); //Tato diablova sranda meni float na decibel cez Logaritmus
    }

    public void SetMusicVolume(float sliderValue)
    {
        MainAudioMixer.SetFloat("musicVolume", DBconvert(sliderValue));
    }

    public void SetEffectsVolume(float sliderValue)
    {
        MainAudioMixer.SetFloat("effectsVolume", DBconvert(sliderValue));
    }
    
    //Konvertuje float na decibely cez logaritmy
    private float DBconvert(float floatValue)
    {
        return (Mathf.Log10(floatValue) * 20);
    }
/*
    private void SaveVolume()
    {
        PlayerPrefs.SetFloat("masterVolume",);
    }
*/
}