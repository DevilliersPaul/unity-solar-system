using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
public class Asteroid : MonoBehaviour
{
    public GameObject mainCamera;
    public GameObject PosUI;
    public GameObject DirUI;
    public Slider sliderMass;
    public TextMeshProUGUI sliderMassValueText;
    public Slider sliderSpeed;
    public TextMeshProUGUI sliderSpeedValueText;
    public Button createButton;
    public Toggle toggleDirX;
    public Toggle toggleDirY;
    public Toggle toggleDirZ;
    public Toggle toggleUseCamPos;
    public Toggle toggleUseCamDir;
    public GameObject cameraScene;
    public GameObject posX;
    public GameObject posY;
    public GameObject posZ;
    public GameObject asteroidPrefab;
    private GameObject asteroidInstance;
    public GravitationalField gravitationelManager;
    public int mass;
    public float speedKm;
    private double massKg;
    private float massMa;
    private bool isPosTog;
    private bool isDirTog;

    private const float MinSp = 0;
    private const float MaxSp = 100;
    private const float MinMa = 1e-20f;
    private const float MaxMa = 1f;
    private const double EarthMassKg = 5.972e24;
    float xDir;
    float yDir;
    float zDir;
    Camera cam;

    void Start()
    {
        cam = Camera.main;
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
            sliderSpeed.value = MinSp;

            sliderMass.onValueChanged.AddListener(OnSliderChangedMass);
            sliderSpeed.onValueChanged.AddListener(OnSliderChangedSpeed);

            OnSliderChangedMass(sliderMass.value);
            OnSliderChangedSpeed(sliderSpeed.value);
        }
        createButton.onClick.AddListener(InstanciateAstre);

        toggleDirX.onValueChanged.AddListener(OnToggleX);
        toggleDirY.onValueChanged.AddListener(OnToggleY);
        toggleDirZ.onValueChanged.AddListener(OnToggleZ);
        toggleUseCamPos.onValueChanged.AddListener(SwitchUsePos);
        toggleUseCamDir.onValueChanged.AddListener(SwitchUseDir);

    }
    public Vector3 GetCamera()
    {
           Vector3 camPos = cam.transform.position;
           Vector3 camDir = cam.transform.forward;
           Vector3 spawnPos = cam.transform.position + cam.transform.forward * 1f;
           return spawnPos;


    }
    void SwitchUseDir(bool state)
    {
        if (state)
        {
            DirUI.SetActive(false);
            isDirTog = true;
        }
        else
        {
            DirUI.SetActive(true);
            isDirTog = false;
        }
       
    }
    void SwitchUsePos(bool state)
    {
        if (state) 
        {
            PosUI.SetActive(false);
            isPosTog= true;
        }
        else
        {
            PosUI.SetActive(true);
            isPosTog = false;
        }
     
    }
   void OnToggleX(bool state)
{
        Debug.Log(state);
        if (state)
            xDir = 1;
        else
            xDir = 0;
}

void OnToggleY(bool state)
{
        Debug.Log(state);
        if (state)
            yDir = 1;
        else
            yDir = 0;

}

void OnToggleZ(bool state)
{
        Debug.Log(state);
        if (state)
            zDir = 1;
        else
            zDir = 0;
}
void InstanciateAstre()
    {
        asteroidInstance = Instantiate(
            asteroidPrefab,
            mainCamera.transform.position + (mainCamera.transform.forward * 0.02f),
            Quaternion.identity
            );


        Verlet info = asteroidInstance.GetComponent<Verlet>();

        //asteroidInstance.transform.localPosition = NewAsteroidPos();
        Vector3 baseScale = asteroidInstance.transform.localScale;

        float mRel = Mathf.Clamp(massMa, MinMa, MaxMa);
        float t = (mRel - MinMa) / (MaxMa - MinMa);
        float sizeFactor = Mathf.Pow(t, 1f / 3f); // 0 a 1
        float minScale = 0.5f;
        float maxScale = 10.0f;
        float finalScale = Mathf.Lerp(minScale, maxScale, sizeFactor);

        asteroidInstance.transform.localScale = baseScale * finalScale;

        Debug.Log("massMa=" + massMa + " scale=" + asteroidInstance.transform.localScale);
        info.SetMass(massMa);

        if (isDirTog)
        {
            info.SetInitialVelocity(cam.transform.forward * speedKm);
        }
        else 
        {
            info.SetInitialVelocity(new Vector3(xDir * speedKm, yDir * speedKm, zDir * speedKm));
        }

        SolarSystemManager.instance.gravitationalField.RegisterObject(info);  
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
        if (isPosTog)
        {
           return GetCamera();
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
