using UnityEngine;

public class PlayerSFX : MonoBehaviour
{
    [Header("Audio Sources")]
    public AudioSource runSource;
    public AudioSource actionSource;

    [Header("SFX Clips")]
    public AudioClip runSFX;
    public AudioClip jumpSFX;
    public AudioClip rollSFX;

    [Header("Volume")]
    public float runVolume = 0.35f;
    public float jumpVolume = 1.5f;
    public float rollVolume = 1.0f;

    private bool isRunSoundPlaying = false;

    private void Awake()
    {
        AudioSource[] sources = GetComponents<AudioSource>();

        if (runSource == null && sources.Length > 0)
            runSource = sources[0];

        if (actionSource == null && sources.Length > 1)
            actionSource = sources[1];

        if (runSource != null)
        {
            runSource.playOnAwake = false;
            runSource.loop = true;
            runSource.volume = runVolume;
        }

        if (actionSource != null)
        {
            actionSource.playOnAwake = false;
            actionSource.loop = false;
            actionSource.volume = 1f;
        }
    }

    public void PlayRunSFX()
    {
        if (runSource == null || runSFX == null) return;
        if (isRunSoundPlaying) return;

        runSource.clip = runSFX;
        runSource.loop = true;
        runSource.volume = runVolume;
        runSource.Play();

        isRunSoundPlaying = true;
    }

    public void StopRunSFX()
    {
        if (runSource == null) return;

        if (isRunSoundPlaying)
        {
            runSource.Stop();
            isRunSoundPlaying = false;
        }
    }

    public void PlayJumpSFX()
    {
        Debug.Log("播放跳躍音效");

        if (actionSource == null)
        {
            Debug.LogWarning("actionSource 沒有指定！");
            return;
        }

        if (jumpSFX == null)
        {
            Debug.LogWarning("jumpSFX 沒有指定！");
            return;
        }

        actionSource.PlayOneShot(jumpSFX, jumpVolume);
    }

    public void PlayRollSFX()
    {
        Debug.Log("播放翻滾音效");

        if (actionSource == null)
        {
            Debug.LogWarning("actionSource 沒有指定！");
            return;
        }

        if (rollSFX == null)
        {
            Debug.LogWarning("rollSFX 沒有指定！");
            return;
        }

        actionSource.PlayOneShot(rollSFX, rollVolume);
    }
}