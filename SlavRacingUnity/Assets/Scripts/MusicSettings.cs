using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

//Nedokazem prist na to ako by som mohol public access modifiers zmenit na privatne alebo ine,
//Neviem ci by to malo nejaky dopad na nieco, ale bolo by to cool

//NOTE: Funkcia ktora zistuje meno funkcie je neskutocne pomala, nepouzivat

public class MusicSettings : MonoBehaviour
{
    [SerializeField] private AudioMixer MainAudioMixer;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private string volumeParameter = "masterVolume";
    
    //Loadne to presety

    //Zachytava zmeny na slideri a spusti SetVolume
    private void Awake()
    {
        volumeSlider.onValueChanged.AddListener(SetVolume);
    }
    //Ukladanie volume pri vypnuti
    private void OnDisable()
    {
        PlayerPrefs.SetFloat(volumeParameter,volumeSlider.value);
    }
    
    //na starte to nacita ulozene hodnoty
    void Start()
    {
        volumeSlider.value = PlayerPrefs.GetFloat(volumeParameter, volumeSlider.value);
    }
    
    //Nastavovanie hodnot
    private void SetVolume(float floatValue)
    {
        MainAudioMixer.SetFloat(volumeParameter, Mathf.Log(floatValue) * 20);
    }
    
}