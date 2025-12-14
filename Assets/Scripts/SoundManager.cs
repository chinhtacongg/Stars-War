using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    private AudioSource audioSource;

    public static SoundManager instance {  get; private set; }

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // phai nam trong scene => ton tai xuyen suot scene
        }
        else
        {
            Destroy(gameObject);
        }
           
    }

    public void PlayAudio(AudioClip clip)
    { 
        if(clip == null)
        {
        audioSource.PlayOneShot(clip);
        }
    }

}
