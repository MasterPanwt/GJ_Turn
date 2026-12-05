using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NotebookInteractable : MonoBehaviour , IInteractable
{
    /*

    2. **日记本**： 
	1.第一次交互：对话框+对应文本
	2.第二以及以后交互：要求提交日记页\*3（分开交三次，每次交完更新进度）
	3.提交完成后：
	3.1渐黑屏
	3.2屏幕文字
	3.3亮屏
	3.4对话框提示困了想睡觉
    */
    [SerializeField] string[] Names { get; }
    [SerializeField] string[] Texts { get; }

    public Collider2D Collider { get; private set; }

    private bool isFirst ;

    private int n ;

    public BedInteractable bed; //睡觉的床的出口拖入

    public void Awake()
    {
        //gameObject.layer = LayerMask.NameToLayer("Interactable");
        Collider = GetComponent<Collider2D>();
        isFirst = true;
        n = 0; //这是判断提交了几次
    }

    public void Start()
    {
        bed = FindFirstObjectByType<BedInteractable>();
    }
    public void Interact(PlayerInteractor player)
    {
        if(isFirst)
        {
            StartCoroutine(FirstDialogue());
            isFirst = false;
        }
        else
        {
            switch(n)
            {
                case 0 :
                BackPackManager.Instance.SubmitItem("日记页" , Submit1);
                break;
                case 1 :
                BackPackManager.Instance.SubmitItem("日记页" , Submit2);
                break;
                case 2 :
                BackPackManager.Instance.SubmitItem("日记页" , Sumbit3);
                break;
            }
        }
        
        
    }
    private void Submit1() 
    {
        BackPackManager.Instance.SubmitItem("日记页" , Submit2);
        //提交第一次后的更新占位
        n ++;
        StartCoroutine(DialogueCoroutine1());
    }
    private void Submit2() 
    {
        BackPackManager.Instance.SubmitItem("日记页" , Sumbit3);
        //提交第二次后的更新占位
        n ++;
        StartCoroutine(DialogueCoroutine2());


    }
    private void Sumbit3() 
    {
        StartCoroutine(DialogueCoroutine3());
        //同步更新ui
        CollectManager.Instance.NextImage();
        bed.canFinish = true; //可以结束这一天


        //SubmitBotton.Instance.isSubmitOBJs = false ; //提交状态设置回去
        //提交第三次后的更新占位
        n ++;
    }
    private IEnumerator DialogueCoroutine1()
    {
        string s1 = "日记本";
        string s3 = "你使用了第一页日记";
        string[] strings1 = {s1};
        string[] strings2 = {s3};
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(strings1, strings2, 1)
        );
    }
    private IEnumerator DialogueCoroutine2()
    {
        string s1 = "日记本";
        string s3 = "你使用了第二页日记";
        string[] strings1 = {s1};
        string[] strings2 = {s3};
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(strings1, strings2, 1)
        );
    }
    private IEnumerator DialogueCoroutine3()
    {
        string s1 = "日记本";
        string s3 = "你使用了第三页日记";
        string[] strings1 = {s1};
        string[] strings2 = {s3};

        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(strings1, strings2, 1)
        );

        ScreenEffectManager.Instance.BlackscreenText("困了想睡觉", 1, 1 , 1, 1, 1);
    }

    private IEnumerator FirstDialogue()
    {
        string s1 = "日记本";
        string s3 = "这是你写的日记，但是好像缺了点什么";
        string[] strings1 = {s1};
        string[] strings2 = {s3};
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(strings1, strings2, 1)
        );
    }
}
