using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Soundmanager : MonoBehaviour
{
    public static Soundmanager instance;
    public AudioSource audioSource;
    public   AudioSource BGMSource;
    //    [SerializeField]
    //private AudioClip jumpAudio, hurtAudio, coinAudio;

    private void Awake()
    {
        instance = this;
        
    }
    private void Start()
    {
        if (GameController.Instance.isGameOver) return;
        audioSource = GetComponent<AudioSource>();
        BGMSource =transform.GetChild(0). GetComponent<AudioSource>();
        LoadBGM();
    }
    private AudioClip LoadSound(string name/*, int playerRole*/)
    {       
        return Resources.Load<AudioClip>("Sound/" + name);
    }
    private AudioClip LoadBGM(string name/*, int playerRole*/)
    {
        return Resources.Load<AudioClip>("GBM/" + name);
    }
    public void GetAudio(string name)
    {
        audioSource.clip = LoadSound(name);
        audioSource.Play();
    }
    public void GetGBM(string name)
    {
        BGMSource.clip = LoadBGM(name);
        BGMSource.Play();
    }
    void LoadBGM()
    {
        switch (SceneManager.GetActiveScene().buildIndex - 1)
        {
            case 0:
                Soundmanager.instance.GetGBM("Soda Bread");
                break;
            case 1:
                Soundmanager.instance.GetGBM("03.split");
                break;
            case 2:
                Soundmanager.instance.GetGBM("20.split");

                break;
            case 3:
                Soundmanager.instance.GetGBM("Snowland");

                break;
        }
    }

}
