using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (SceneManager.GetActiveScene().buildIndex == 4)
        {
            Stop();
        }
    }

    public void Play()
    {
        AudioManagerBetinhaV2.instance.StartMusic();
    }
    
    public void Stop()
    {
        AudioManagerBetinhaV2.instance.StopMusic();
    }
}