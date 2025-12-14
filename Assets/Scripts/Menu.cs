
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    [SerializeField] private AudioClip clickAudio;
   
    public void PlayButton()
    {
        SoundManager.instance.PlayAudio(clickAudio);
        SceneManager.LoadScene(1);
    }

    public void Quit()
    {
        SoundManager.instance.PlayAudio(clickAudio);
        Application.Quit();
    }

}
