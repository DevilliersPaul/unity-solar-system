using UnityEngine;

public class SettingsMenu : MonoBehaviour
{
    public  SolarSystemManager solarSystemManager;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject pause;
    [SerializeField] private GameObject play;
    private bool isOpen = true;
    private bool isPaused = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void ToggleMenu()
    {
        isOpen = !isOpen;
        settingsPanel.SetActive(isOpen);
    }
    public void TogglePause()
    {
        isPaused = !isPaused;
        if (isPaused)
        {
            pause.SetActive(false);
            play.SetActive(true);
            Time.timeScale = 0f;
            solarSystemManager.timeStep = 0;
        }
        else
        {
            pause.SetActive(true);
            play.SetActive(false);
            Time.timeScale = 1f;
            solarSystemManager.timeStep = 3600;
        }
    }
}

