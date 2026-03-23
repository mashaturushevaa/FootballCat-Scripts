using UnityEngine;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    public GameObject settingsPanel;
    public Slider musicSlider; // Повзунок для МУЗИКИ
    public Slider sfxSlider;   // Повзунок для ЕФЕКТІВ (кліки, удари)

    void Start()
    {
        // Завантажуємо збережені налаштування
        musicSlider.value = PlayerPrefs.GetFloat("MusicVolume", 1f);
        sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume", 1f);

        // Коли рухаємо повзунки - оновлюємо звук
        musicSlider.onValueChanged.AddListener(delegate { UpdateVolumes(); });
        sfxSlider.onValueChanged.AddListener(delegate { UpdateVolumes(); });

        UpdateVolumes();
    }

    public void UpdateVolumes()
    {
        // Зберігаємо налаштування в пам'ять гри
        PlayerPrefs.SetFloat("MusicVolume", musicSlider.value);
        PlayerPrefs.SetFloat("SFXVolume", sfxSlider.value);
        AudioSource[] allAudio = FindObjectsOfType<AudioSource>();
        foreach (AudioSource audio in allAudio)
        {
            if (audio.loop) 
            {
                audio.volume = musicSlider.value;
            }
            else 
            {
                audio.volume = sfxSlider.value;
            }
        }
    }

    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }
}


