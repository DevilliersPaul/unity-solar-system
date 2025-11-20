using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public GameObject asteroid;
    public Slider sliderMass;
    public TextMeshProUGUI sliderMassValueText;
    public Slider sliderSpeed;
    public TextMeshProUGUI sliderSpeedValueText;
    public Button button;
    public int mass;
    public double speedKm;
    private double massKg;             
    private float massMa;

    private const float MinSp = 0;
    private const float MaxSp = 100;
    private const float MinMa = 1e-20f;
    private const float MaxMa = 1.6e-4f;   
    private const double EarthMassKg = 5.972e24;     

    void Start()
    {
        sliderMassValueText.text = "Mass: " + mass;
        sliderSpeedValueText.text = "Speed: " + speedKm;
        if (sliderMass != null)
        {
            sliderMass.minValue = MinMa;
            sliderMass.maxValue = MaxMa;
            sliderMass.wholeNumbers = false;
            sliderMass.value = MinMa;

            sliderSpeed.minValue = MinSp;
            sliderSpeed.maxValue = MaxSp;
            sliderSpeed.wholeNumbers = false;
            sliderSpeed.value = MinMa;

            sliderMass.onValueChanged.AddListener(OnSliderChangedMass);
            sliderSpeed.onValueChanged.AddListener(OnSliderChangedSpeed);

            OnSliderChangedMass(sliderMass.value);
            OnSliderChangedSpeed(sliderMass.value);
        }
    }
    void OnSliderChangedMass(float value)
    {
        massMa = value;
        massKg = massMa * EarthMassKg;
        UpdateSliderMass();
    }
    void OnSliderChangedSpeed(float value)
    {
        speedKm = value;
        UpdateSliderSpeed();
    }

    void UpdateSliderMass()
    {
        if (sliderMassValueText != null)
        {
            sliderMassValueText.text = "Mass: " + massMa.ToString("0.00E0") + " ma";
        }
    }
    void UpdateSliderSpeed()
    {
        if (sliderSpeedValueText != null)
        {
            sliderSpeedValueText.text = "Speed: " + Math.Round(speedKm,4) + " km/s";
        }
    }

    public double GetMassKg()
    {
        return massKg;
    }
}
