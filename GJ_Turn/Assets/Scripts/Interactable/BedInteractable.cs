using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;
using UnityEngine.UI;
using UnityEngine.Events;

/*
1. 判断当前是否获得通关道具
2. 是：
	- 对话框
	- 对话框结束后黑屏+播放上床音频（cloth-rustle，按需剪辑，可在cut.audio在线剪辑）
	- 转到下一个场景。
	- 亮屏+播放起床音频（clock的二选一，按需剪辑）
	- 起床后一个对话框
3. 否:
	 - 对话框
*/
public class BedInteractable : MonoBehaviour, IInteractable
{
    public Collider2D Collider { get; private set; }

    public static BedInteractable Instance {get ;private set;}

    //public GameObject keyGameObject;

    //public string keyGameObjectName; //关键物品名

    //新场景名已经改为直接到下一个场景的函数了
    //public string newSceneName;

    public AudioClip wakeUpClip;
    public AudioClip bedSleepClip;

    private int n = 0 ; //记录已经切换几次场景了
    public bool canFinish = false;
    [Header("达成通过条件前的内容")]
    /*这是原来的内容，麻烦写到对应控制台处-_-
    string s1 = "床";
        string s2 = "主角";
        string s3 = "(强大的吸引力)";
        string s4 = "就躺一下......?";
        string s5 = "不行不行！(ﾟДﾟ;≡;ﾟДﾟ)";
        string s6 = "现在倒下可就再也起不来了！";
        string[] strings1 = {s1,s2,s2,s2};
        string[] strings2 = {s3,s4, s5, s6};
    */

    [SerializeField] public string[] name1; 
    [SerializeField] public string[] text1; 
    [Header("达成通过条件时的内容")]
    /*
    //string s1 = "床";
        string s2 = "主角";
        string s3 = "果然我还是最适合睡觉呀( ˘ω˘ )";
        string s4 = "喜欢躺床上真是对不起，闹钟大人放过我吧(╥_╥)";
        string[] strings1 = {s2};
        string[] strings2 = {s3};
        string[] strings3 = {s4};
    */
    [SerializeField] public string[] name2; 
    [SerializeField] public string[] text2;

    [Header("1到2起床对话框内容")]
    [SerializeField] public string[] name3; 
    [SerializeField] public string[] text3;

    [Header("2到3起床对话框内容")]
    [SerializeField] public string[] name4; 
    [SerializeField] public string[] text4;

    public UnityEvent onAlarm;


    public void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
        DontDestroyOnLoad(gameObject);
        gameObject.layer = LayerMask.NameToLayer("Interactable");
        Collider = GetComponent<Collider2D>();
        DontDestroyOnLoad(this.gameObject);
    }
    public void Interact(PlayerInteractor player)
    {
        /*
        PlayerController pc = player.GetComponentInParent<PlayerController>();
        PlayerFadeController pfc = player.GetComponentInParent<PlayerFadeController>();
        if (pfc.fadeNum > 50)
        {
            pc.PlayerDie();
        }
        */

        //bool canFinish = false;
        /*
        foreach(GameObject backPackItem in BackPackUI.Instance.backPackItems)
        {
            
            if(keyGameObjectName == backPackItem.name)
            {
                canFinish = true;
            }
            
        }
        */
        if(canFinish)
        {
            StartCoroutine(FinishedCoroutine());
            //同步更新ui
            CollectManager.Instance.NextImage();
        }
        else
        {
            StartCoroutine(UnFinishedCoroutine());
        }
    }
    private IEnumerator FinishedCoroutine()
    {
        canFinish = false;
        
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(name2, text2, name2.Length)
        );
        //上床音效占位
        AudioSourcePool.Instance.PlaySound(bedSleepClip,AudioSourcePool.SfxId.BedSleep , 4 ,true);
        //Debug.Log(SceneManager.GetActiveScene().buildIndex + 1);
        //Debug.Log(SceneManager.GetSceneByBuildIndex(SceneManager.GetActiveScene().buildIndex + 1).name);

        PlayerController.Instance.canMove = false;
        yield return StartCoroutine(SceneLoader.Instance.TransitionCoroutine
        (GetNextSceneName() , 4)); //获取当前激活场景的下标的下一个场景
        //起床音效占位
        onAlarm?.Invoke();
        AudioSourcePool.Instance.PlaySound(wakeUpClip,AudioSourcePool.SfxId.WakeUp);
        switch(n)
        {
            case 0 : //由1切到2
            PlayerController.Instance.GetComponentInChildren<PlayerFadeController>().SetFadeNum(51);
            yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(name3, text3, name3.Length)
            );
            Debug.Log("切换到turn2");
            n++; 
            break;
            case 1 : //由2切到3
            PlayerController.Instance.GetComponentInChildren<PlayerFadeController>().SetFadeNum(75);
            yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(name4, text4, name4.Length)
            );
            Debug.Log("切换到turn3");

            break;
        }

        BackPackUI.Instance.CloneItem(); //克隆物品


        //起床对话框
        

    }
    private IEnumerator UnFinishedCoroutine()
    {
        
        //没收集到道具对话框
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(name1, text1, name1.Length)
        );
    }

    public static string GetNextSceneName()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = currentIndex + 1;

        // 1. 安全检查：防止索引越界
        if (nextIndex >= SceneManager.sceneCountInBuildSettings)
        {
            Debug.LogWarning("已经是最后一个场景，没有下一个场景。");
            return string.Empty;
        }

        // 2. 通过 SceneUtility 获取路径，再提取文件名（不含扩展名）
        string scenePath = SceneUtility.GetScenePathByBuildIndex(nextIndex);
        string sceneName = Path.GetFileNameWithoutExtension(scenePath);

        return sceneName;
    }
}