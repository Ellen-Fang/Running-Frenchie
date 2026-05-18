using System.Collections;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class VideoToGameOver : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public string nextSceneName = "GameOverScene";
    public float delayAfterVideo = 0f;

    private AsyncOperation loadOperation;

    void Start()
    {
        if (videoPlayer == null)
            videoPlayer = GetComponent<VideoPlayer>();

        if (videoPlayer == null)
        {
            Debug.LogError("找不到 VideoPlayer 元件！");
            return;
        }

        videoPlayer.playOnAwake = false;
        videoPlayer.waitForFirstFrame = true;
        videoPlayer.skipOnDrop = false;

        videoPlayer.loopPointReached += OnVideoFinished;

        StartCoroutine(PreloadNextScene());

        videoPlayer.Play();
    }

    IEnumerator PreloadNextScene()
    {
        loadOperation = SceneManager.LoadSceneAsync(nextSceneName);
        loadOperation.allowSceneActivation = false;

        while (loadOperation.progress < 0.9f)
        {
            yield return null;
        }
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        StartCoroutine(ActivateScene());
    }

    IEnumerator ActivateScene()
    {
        yield return new WaitForSeconds(delayAfterVideo);

        if (loadOperation != null)
            loadOperation.allowSceneActivation = true;
        else
            SceneManager.LoadScene(nextSceneName);
    }
}