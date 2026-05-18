using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class IntroVideoController : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public string nextSceneName = "StartScene";
    public float delayAfterVideo = 0f;

    private AsyncOperation loadOperation;
    private bool videoFinished = false;

    void Start()
    {
        videoPlayer.playOnAwake = false;
        videoPlayer.waitForFirstFrame = true;
        videoPlayer.skipOnDrop = false;

        videoPlayer.prepareCompleted += OnPrepared;
        videoPlayer.loopPointReached += OnVideoFinished;

        // 先背景載入下一個場景
        StartCoroutine(PreloadNextScene());

        videoPlayer.Prepare();
    }

    IEnumerator PreloadNextScene()
    {
        loadOperation = SceneManager.LoadSceneAsync(nextSceneName);
        loadOperation.allowSceneActivation = false;

        // 讓場景先載到 90%
        while (loadOperation.progress < 0.9f)
        {
            yield return null;
        }
    }

    void OnPrepared(VideoPlayer vp)
    {
        vp.Play();
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        videoFinished = true;
        StartCoroutine(ActivateSceneAfterDelay());
    }

    IEnumerator ActivateSceneAfterDelay()
    {
        yield return new WaitForSeconds(delayAfterVideo);

        if (loadOperation != null)
        {
            loadOperation.allowSceneActivation = true;
        }
        else
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}