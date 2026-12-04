using UnityEngine;
using UnityEngine.Audio;

public class AudioSettings : MonoBehaviour
{
    public AudioMixer audioMixer;

    // Change the master volume
    public void SetMasterVolume(float volume) {
        audioMixer.SetFloat("MasterVolume", ConvertToDecibels(volume));
    }

    // Change the music volume
    public void SetMusicVolume(float volume) {
        audioMixer.SetFloat("MusicVolume", ConvertToDecibels(volume));
    }

    // Change the SFX volume
    public void SetSFXVolume(float volume) {
        audioMixer.SetFloat("SFXVolume", ConvertToDecibels(volume));
    }

    // Converts slider values into decibels
    private float ConvertToDecibels(float volume) {
        return Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20f;
    }
}
