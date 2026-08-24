using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class VolumeSettings : MonoBehaviour
{
    // Reference to the AudioMixer and the sliders for master, music, and SFX volume
    public AudioMixer audioMixer;
    public Slider masterSlider;
    public Slider musicSlider;
    public Slider sfxSlider;

    // Method to set the master volume based on the slider value
    public void SetMasterVolume(float volume)
    {
        if (volume <= 0.0001f) // Avoid log of zero or negative
        {
            audioMixer.SetFloat("MasterVolume", -80f); // Set to minimum volume
        }
        else
        {
            audioMixer.SetFloat("MasterVolume", Mathf.Log10(volume) * 20);
        }
    }

    // Method to set the music volume based on the slider value
    public void SetMusicVolume(float volume)
    {
        if (volume <= 0.0001f) // Avoid log of zero or negative
        {
            audioMixer.SetFloat("MusicVolume", -80f); // Set to minimum volume
        }
        else
        {
            audioMixer.SetFloat("MusicVolume", Mathf.Log10(volume) * 20);
        }
    }

    // Method to set the SFX volume based on the slider value
    public void SetSfxVolume(float volume)
    {
        if (volume <= 0.0001f) // Avoid log of zero or negative
        {
            audioMixer.SetFloat("SfxVolume", -80f); // Set to minimum volume
        }
        else
        {
            audioMixer.SetFloat("SfxVolume", Mathf.Log10(volume) * 20);
        }
    }
}
