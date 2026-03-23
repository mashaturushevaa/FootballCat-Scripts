using UnityEngine;
using UnityEngine.UI; // Для роботи з кнопками

public class ButtonSoundClick : MonoBehaviour
{
    public AudioClip buttonClickSound; 
    private AudioSource audioSource;

    void Start()
    {
        // Створюємо невидимий магнітофон для кнопок
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        
        Button[] allButtons = FindObjectsOfType<Button>(true);
        foreach (Button btn in allButtons)
        {
            // Автоматично додаємо до кожної кнопки звук
            btn.onClick.AddListener(PlayClick);
        }
    }

    void PlayClick()
    {
        // Зчитуємо гучність саме для ЕФЕКТІВ (SFX)
        float sfxVol = PlayerPrefs.GetFloat("SFXVolume", 1f);
        audioSource.volume = sfxVol;
        
        // Відтворюємо звук
        if (buttonClickSound != null)
        {
            audioSource.PlayOneShot(buttonClickSound);
        }
    }
}