using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Джерела звуку (Audio Sources)")]
    public AudioSource musicSource; 
    public AudioSource sfxSource;   

    [Header("Аудіо кліпи (Файли)")]
    public AudioClip kickSound;     
    public AudioClip goalSound;     
    public AudioClip winSound;      
    
    public AudioClip menuMusic; 
    public AudioClip gameMusic; 

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); 
        }
        else
        {
            Destroy(gameObject);
        }
    }

    //  ФУНКЦІЇ ДЛЯ ПЕРЕМИКАННЯ 
    public void PlayMenuMusic()
    {
        if (menuMusic != null && musicSource != null)
        {
            if (musicSource.clip == menuMusic && musicSource.isPlaying) return; // Вже грає
            
            musicSource.clip = menuMusic;
            musicSource.loop = true;
            musicSource.volume = PlayerPrefs.GetFloat("MusicVolume", 1f); 
            musicSource.Play();
        }
    }

    public void PlayGameMusic()
    {
        if (gameMusic != null && musicSource != null)
        {
            if (musicSource.clip == gameMusic && musicSource.isPlaying) return; // Вже грає
            
            musicSource.clip = gameMusic;
            musicSource.loop = true;
            musicSource.volume = PlayerPrefs.GetFloat("MusicVolume", 1f); 
            musicSource.Play();
        }
    }

    public void PlayKickSound()
    {
        float sfxVol = PlayerPrefs.GetFloat("SFXVolume", 1f);
        if (kickSound != null && sfxSource != null) 
            sfxSource.PlayOneShot(kickSound, sfxVol); 
    }

    public void PlayGoalSound()
    {
        float sfxVol = PlayerPrefs.GetFloat("SFXVolume", 1f);
        if (goalSound != null && sfxSource != null) 
            sfxSource.PlayOneShot(goalSound, sfxVol);
    }

    public void PlayWinSound()
    {
        float sfxVol = PlayerPrefs.GetFloat("SFXVolume", 1f);
        if (winSound != null && sfxSource != null)
        {
            musicSource.Stop(); 
            sfxSource.PlayOneShot(winSound, sfxVol); 
        }
    }

    public void ResetMusic()
    {
        if (sfxSource != null) sfxSource.Stop(); 
        PlayGameMusic(); // Після рестарту грає ігрова музика
    }
}
