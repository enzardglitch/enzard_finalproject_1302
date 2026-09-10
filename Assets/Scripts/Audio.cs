using System;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;

public class Audio : MonoBehaviour
{
    [SerializeField]
    private AudioSource[] bgm;

    [SerializeField]
    private AudioSource[] sfx;

    [SerializeField]
    private AudioMixer mixer; //find way to save volume

    [SerializeField]
    public static Audio instance;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return; // Exit early so the rest of Awake doesn't run
        }

        // Set this object as the definitive instance and protect it from scene loads
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        LoadVolumes();
        PlayBGM(0);
    }

    private void StopAllBGM()
    {
        foreach (AudioSource background in bgm)
        {
            background.Stop();

        }
    }

    public void PlayBGM(int index)
    {
        StopAllBGM();
        if (index < 0 || index >= bgm.Length)
        {
            Debug.LogError("Invalid BGM index: " + index);
            return;
        }
        bgm[index].Play();
    }

    public void PlaySFX(int index)
    {
        if (index < 0 || index >= sfx.Length)
        {
            Debug.LogError("Invalid SFX index: " + index);
            return;
        }
        sfx[index].PlayOneShot(sfx[index].clip);
    }

    public void AdjustMasterVolume(float volume)
    {
        mixer.SetFloat("Master", volume);
        PlayerPrefs.SetFloat("Master", volume);
        PlayerPrefs.Save();
    }

    public void AdjustBGM(float volume)
    {
        mixer.SetFloat("BGM", volume);
        PlayerPrefs.SetFloat("BGM", volume);
        PlayerPrefs.Save();
    }

    public void AdjustSFX(float volume)
    {
        mixer.SetFloat("SFX", volume);
        PlayerPrefs.SetFloat("SFX", volume);
        PlayerPrefs.Save();
    }

    public void LoadVolumes()
    {
        mixer.SetFloat("Master", PlayerPrefs.GetFloat("Master", 0f));
        mixer.SetFloat("BGM", PlayerPrefs.GetFloat("BGM", 0f));
        mixer.SetFloat("SFX", PlayerPrefs.GetFloat("SFX", 0f));
    }
}
