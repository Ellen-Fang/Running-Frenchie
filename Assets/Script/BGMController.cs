using UnityEngine;

public class BGMSceneController : MonoBehaviour
{
    public enum BGMType
    {
        Menu,
        Game,
        GameOver
    }

    public BGMType bgmType;

    private void Start()
    {
        if (AudioManager.Instance == null)
        {
            Debug.LogWarning("找不到 AudioManager，請確認 OpeningScene 有放 AudioManager 物件。");
            return;
        }

        switch (bgmType)
        {
            case BGMType.Menu:
                AudioManager.Instance.PlayMenuBGM();
                break;

            case BGMType.Game:
                AudioManager.Instance.PlayGameBGM();
                break;

            case BGMType.GameOver:
                AudioManager.Instance.PlayGameOverBGM();
                break;
        }
    }
}