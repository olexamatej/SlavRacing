using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

//NOTE: Funkcia ktora zistuje meno funkcie je neskutocne pomala, nepouzivat

public class MusicSettings : MonoBehaviour
{
    [SerializeField] private AudioMixer MainAudioMixer;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private string volumeParameter;
    
    //Loadne to presety

    //Zachytava zmeny na slideri a spusti SetVolume
    private void Awake()
    {
        volumeSlider.value = PlayerPrefs.GetFloat(volumeParameter, volumeSlider.value);
    }
    //Ukladanie volume pri vypnuti
    private void OnDisable()
    {
        PlayerPrefs.SetFloat(volumeParameter,volumeSlider.value);
        PlayerPrefs.Save();
    }
    
    //na starte to nacita ulozene hodnoty
    void Start()
    {
        volumeSlider.onValueChanged.AddListener(SetVolume);
        MainAudioMixer.SetFloat(volumeParameter, Mathf.Log(volumeSlider.value) * 20);

    }

    //Nastavovanie hodnot
    private void SetVolume(float floatValue)
    {
        MainAudioMixer.SetFloat(volumeParameter, Mathf.Log(floatValue) * 20);
    }
    
}