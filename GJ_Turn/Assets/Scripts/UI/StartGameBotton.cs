using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartGameBotton : MonoBehaviour
{
    [Tooltip("填入第一个轮回场景")]
    public string firstTurn ;

    [SerializeField]public string[] IntroText ;
    [SerializeField]public string[] IntroName ;
    public void StartGame()
    {
        StartCoroutine(IntroGame());
    }

    public void QuitGame() //退出游戏
    {
        Application.Quit();
    }

    public IEnumerator IntroGame()
    {
        yield return StartCoroutine(DialogueBox.Instance.SetDialogueBox(IntroName , IntroText , IntroName.Length)); 
        SceneLoader.Instance.TransitionToScene(firstTurn);
    }

}
