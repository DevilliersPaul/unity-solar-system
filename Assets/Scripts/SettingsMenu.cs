using TMPro;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    public  SolarSystemManager solarSystemManager;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject pause;
    [SerializeField] private GameObject play;
    [SerializeField] private Slider sliderTime;
    [SerializeField] private TextMeshProUGUI sliderTextTime;
    private bool isOpen = true;
    private bool isPaused = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Start()
    {
        sliderTime.minValue = 0;
        sliderTime.maxValue = 9600;

        solarSystemManager.timeStep = 0;
        sliderTime.value = 0;

        sliderTime.onValueChanged.AddListener(OnSliderChangedTime);
        UpdateSliderTime();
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
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }
}

