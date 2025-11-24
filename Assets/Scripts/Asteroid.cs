using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class NewMonoBehaviourScript : MonoBehaviour
{
    public GameObject asteroid;
    public Slider sliderMass;
    public TextMeshProUGUI sliderMassValueText;
    public Slider sliderSpeed;
    public TextMeshProUGUI sliderSpeedValueText;
    public Button createButton;
    public Toggle togglePos;
    public GameObject cameraScene;
    public GameObject posX;
    public GameObject posY;
    public GameObject posZ;
    public GameObject asteroidPrefab; 
    private GameObject asteroidInstance;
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
        createButton.onClick.AddListener(InstanciateAstre);
    }
    void InstanciateAstre()
    {
        Debug.Log("asteroid Created!");
        asteroidInstance = Instantiate(asteroidPrefab);
        asteroidInstance.transform.localPosition = NewAsteroidPos();
        Vector3 baseScale = asteroidInstance.transform.localScale;

        float mRel = Mathf.Clamp(massMa, MinMa, MaxMa);
        float t = (mRel - MinMa) / (MaxMa - MinMa);
        float sizeFactor = Mathf.Pow(t, 1f / 3f); // 0 a 1
        float minScale = 0.5f;
        float maxScale = 3.0f;
        float finalScale = Mathf.Lerp(minScale, maxScale, sizeFactor);

        asteroidInstance.transform.localScale = baseScale * finalScale;

        Debug.Log("massMa=" + massMa + " scale=" + asteroidInstance.transform.localScale);
    }
    Vector3 NewAsteroidPos()
    {
        string textPosX = posX.GetComponent<TMP_InputField>().text;
        string textPosY = posY.GetComponent<TMP_InputField>().text;
        string textPosZ = posZ.GetComponent<TMP_InputField>().text;
        int pX;
        int pY;
        int pZ;
        if (int.TryParse(textPosX, out pX))
        {
            Debug.Log("Pos X = " + pX);
        }
        if (int.TryParse(textPosY, out pY))
        {
            Debug.Log("Pos Y = " + pY);
        }
        if (int.TryParse(textPosZ, out pZ))
        {
            Debug.Log("Pos Z = " + pZ);
        }
        return new Vector3(pX, pY, pZ);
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
            sliderSpeedValueText.text = "Speed: " + Math.Round(speedKm, 4) + " km/s";
        }
    }

    public double GetMassKg()
    {
        return massKg;
    }
    void Update()
    {

    }
}
