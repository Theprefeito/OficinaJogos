
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class TimelineSceneTransition : MonoBehaviour
{
    public PlayableDirector director;
    public string nextSceneName = "Level1";

    void OnEnable()
    {
        director.stopped += OnTimelineFinished;
    }

    void Start()
    {
        director.Play();
    }

    void OnDisable()
    {
        director.stopped -= OnTimelineFinished;
    }

    void OnTimelineFinished(PlayableDirector playableDirector)
    {
        SceneManager.LoadScene(nextSceneName);
    }
}
