using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance { get ; private set;}

    private Transform playerTransform;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }

        DontDestroyOnLoad(gameObject); //加载新场景不销毁这个


    }

    //加载新场景

    public void TransitionToScene(string sceneName , float _duration = 1 ,string[] _name = null, string[] _text = null)
    {

        StartCoroutine(TransitionCoroutine(sceneName , _duration ,_name , _text));
        
    }

    public IEnumerator TransitionCoroutine(string newSceneName , float _duration = 1 ,string[] _name = null, string[] _text = null )
    {
        //保存所有持久化数据

        //淡出场景
        //yield return StartCoroutine(ScreenFader.Instance.FadeSceneOut()); 
        yield return ScreenEffectManager.Instance.ScreenFadeTrans(Color.black, 1f, 1f).WaitForCompletion();

        //异步加载新场景
        yield return SceneManager.LoadSceneAsync(newSceneName); //新方法

        yield return new WaitForSecondsRealtime(_duration);

        //加载所有数据

        //获取场景过度的位置 
        SceneEntrance entrance = FindObjectOfType<SceneEntrance>();


        
        //设置进入游戏的位置
        SetEnteringPosition(entrance);

        //淡入新场景
        //yield return StartCoroutine(ScreenFader.Instance.FadeSceneIn());
        yield return ScreenEffectManager.Instance.ScreenFadeTrans(Color.black, 0f, 1f).WaitForCompletion();

        if(_text != null && _name != null) //选择是否开始对话框
        {
            yield return DialogueBox.Instance.SetDialogueBox(_name , _text , _name.Length);
        }
    }

    private void SetEnteringPosition(SceneEntrance entrance)
    {
        Transform entranceTransform = entrance.transform;
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        playerTransform.position = entranceTransform.position;
    }
}
