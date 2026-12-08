using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuPanel : MonoBehaviour
{
    [Tooltip("填入第一个轮回场景")]
    public string firstTurn ;

    [Header("开始游戏引入对话")]
    [SerializeField]public string[] IntroText ;
    [SerializeField]public string[] IntroName ;

    public GameObject AudioSettingPanel;
    public GameObject HelpPanel;

    void Start()
    {
        AudioSettingPanel.SetActive(false);
        HelpPanel.SetActive(false);
    }
    public void StartGame()
    {
        StartCoroutine(IntroGame());
    }

    public void QuitGame() //退出游戏
    {
        Application.Quit();
    }

    public IEnumerator IntroGame() //介绍游戏
    {
        yield return StartCoroutine(DialogueBox.Instance.SetDialogueBox(IntroName , IntroText , IntroName.Length)); 
        SceneLoader.Instance.TransitionToScene(firstTurn);
    }

    public void OpenSetting()
    {
        AudioSettingPanel.SetActive(true);
    }

    public void BackMenu()
    {
        AudioSettingPanel.SetActive(false);
    }

    public void BackAudioSetting()
    {
        HelpPanel.SetActive(false);
        AudioSettingPanel.SetActive(true);
    }

    public void OpenHelpPanel()
    {
        HelpPanel.SetActive(true);
        AudioSettingPanel.SetActive(false);
    }
}
