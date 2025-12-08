using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject pause;
    [SerializeField] private GameObject play;
    [SerializeField] private GameObject planetInfos;
    [SerializeField] private GameObject buttonDisplayPlanetInfos;
    [SerializeField] private GameObject cameraInputs;
    [SerializeField] private Slider sliderTime;
    [SerializeField] private TextMeshProUGUI sliderTextTime;
    [SerializeField] private TextMeshProUGUI planetPositionText;
    [SerializeField] private TextMeshProUGUI planetSpeedText;
    [SerializeField] private TextMeshProUGUI planetMassText;
    [SerializeField] private Toggle toggleDisplayArrows;
    [SerializeField] private Toggle toggleIgnoreSun;
    [SerializeField] private Toggle toggleSetField3D;
    [SerializeField] private Toggle toggleSetCircularField;
    [SerializeField] private Slider sliderDensity;
    [SerializeField] private Slider sliderVectorOffset;
    [SerializeField] private Slider sliderNumberCircle;
    private bool isOpen = true;
    private bool isPaused = true;
    private const double EarthMassKg = 5.972e24;

    private GameObject aimObject;
    private SolarSystemManager solarSystemManager;

    private void Start()
    {
        sliderTime.minValue = 0;
        sliderTime.maxValue = 9600;

        solarSystemManager = SolarSystemManager.instance;

        solarSystemManager.timeStep = 0;
        sliderTime.value = 0;

        sliderTime.onValueChanged.AddListener(OnSliderChangedTime);
        sliderDensity.onValueChanged.AddListener(OnChangeSliderDensity);
        sliderVectorOffset.onValueChanged.AddListener(OnChangeSliderVectorOffset);
        sliderNumberCircle.onValueChanged.AddListener(OnChangeSliderNumberCircle);
        UpdateSliderTime();
        SetPlanetInfosVisible(false);
    }
    void OnSliderChangedTime(float value)
    {
        if (isPaused) return;
        solarSystemManager.timeStep = value;
       
        UpdateSliderTime();
    }
    void UpdateSliderTime()
    {
        if (sliderTextTime != null)
        {
            sliderTextTime.text = "TimeStep: " + solarSystemManager.timeStep;
        }
    }
    public void ToggleMenu()
    {
        isOpen = !isOpen;
        settingsPanel.SetActive(isOpen);
    }

    public void TogglePause()
    {
        isPaused = !isPaused;

        pause.SetActive(!isPaused);
        play.SetActive(isPaused);

        if (isPaused)
        {
            solarSystemManager.timeStep = 0;
            sliderTime.value = 0;
        }
        else
        {
            solarSystemManager.timeStep = 3600;
            sliderTime.value = 3600;
        }

        UpdateSliderTime();
    }

    public void ResetLevel()
    {
        TogglePause();

        for(int i = solarSystemManager.astralObjects.Count - 1; i > 0 ; i--)
        {
            if (i < solarSystemManager.initAstralObjectsCount)
            {
                solarSystemManager.astralObjects[i].Reinitialize();
            }
            else
            {
                Destroy(solarSystemManager.astralObjects[i].gameObject);
                solarSystemManager.astralObjects.RemoveAt(i);
            }
        }
    }

    public void SetPlanetInfosVariables(GameObject obj)
    {
        aimObject = obj;
    }

    private void UpdatePlanetInfos()
    {
        Vector3 planetPos = aimObject.transform.position * solarSystemManager.astronomicUnit;

        planetPositionText.text ="X: " + planetPos.x.ToString("0.00E0") + " m\n" + "Y: " + planetPos.y.ToString("0.00E0") + " m\n" + "Z: " + planetPos.z.ToString("0.00E0") + " m";


        Verlet verlet = aimObject.GetComponent<Verlet>();

        double speedMS = verlet.GetSpeed() * solarSystemManager.astronomicVelocity;
        double speedKmS = speedMS / 1000.0;

        double massKg = verlet.GetMass() * solarSystemManager.astronomicMass;
        double massEarth = massKg / EarthMassKg;

        planetSpeedText.text = "Speed: " + ChangeFormat(speedKmS, "km/s");
        planetMassText.text = "Mass: " + ChangeFormat(massKg, "kg") + " (" + massEarth.ToString("0.00") + " M)";
}

    private void UpdateArrows()
    {
        VectorialField vectorialField = aimObject.GetComponent<VectorialField>();
        vectorialField.DisplayField(toggleDisplayArrows.isOn);
        vectorialField.IgnoreSun(toggleIgnoreSun.isOn);
        vectorialField.SetField3D(toggleSetField3D.isOn);
        vectorialField.SetCircularField(toggleSetCircularField.isOn);
    }

    public void SetPlanetInfosMenuVisible()
    {
        planetInfos.SetActive(!planetInfos.activeSelf);
    }

    public void SetPlanetInfosVisible(bool visible)
    {
        buttonDisplayPlanetInfos.SetActive(visible);
        planetInfos.SetActive(visible);
    }

    private void OnChangeSliderDensity(float density)
    {
        aimObject.GetComponent<VectorialField>().UpdateDensity((int)density);
    }
    private void OnChangeSliderVectorOffset(float vectorOffset)
    {
        aimObject.GetComponent<VectorialField>().UpdateVectorOffset(vectorOffset);
    }
    private void OnChangeSliderNumberCircle(float numberCircle)
    {
        aimObject.GetComponent<VectorialField>().UpdateNumberCircle((int)numberCircle);
    }

    private void Update()
    {
        if(aimObject)
        {
            UpdatePlanetInfos();
            UpdateArrows();
            DisplayArrowsParameters(toggleDisplayArrows.isOn);
        }
    }
    private string ChangeFormat(double value, string unit)
    {
        return value.ToString("0.00E0") + " " + unit;
    }

    private void DisplayArrowsParameters(bool display)
    {
        toggleIgnoreSun.gameObject.SetActive(display);
        toggleSetCircularField.gameObject.SetActive(display);
        toggleSetField3D.gameObject.SetActive(display);
        sliderDensity.gameObject.SetActive(display);
        sliderVectorOffset.gameObject.SetActive(display);
        sliderNumberCircle.gameObject.SetActive(display && toggleSetCircularField.isOn);
    }

    public void DisplayCameraInputs()
    {
        cameraInputs.SetActive(!cameraInputs.activeSelf);
    }
}