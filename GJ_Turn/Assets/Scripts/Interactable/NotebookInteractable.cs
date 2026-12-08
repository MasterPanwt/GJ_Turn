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
    [Header("初见日记")]
    [SerializeField] string[] Name0;
    [SerializeField] string[] Text0;

    [Header("第一页日记")]
    [SerializeField] string[] Name1;
    [SerializeField] string[] Text1;

    [Header("第二页日记")]
    [SerializeField] string[] Name2;
    [SerializeField] string[] Text2;

    [Header("第三页日记")]
    [SerializeField] string[] Name3;
    [SerializeField] string[] Text3;

    [Header("看完日记")]
    [SerializeField] string[] Name4;
    [SerializeField] string[] Text4;


    public Collider2D Collider { get; private set; }

    private bool isFirst ;

    private int n ;

    public BedInteractable bed; //睡觉的床的出口

    public void Awake()
    {
        bed = FindFirstObjectByType<BedInteractable>();
        //gameObject.layer = LayerMask.NameToLayer("Interactable");
        Collider = GetComponent<Collider2D>();
        isFirst = true;
        n = 0; //这是判断提交了几次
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
        /*
        //同步更新ui已经统一移去床脚本了
        CollectManager.Instance.NextImage();
        */
        bed.GetComponent<BedInteractable>().canFinish = true; //可以结束这一天


        //SubmitBotton.Instance.isSubmitOBJs = false ; //提交状态设置回去
        //提交第三次后的更新占位
        n ++;
    }
    private IEnumerator DialogueCoroutine1()
    {
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(Name1, Text1, Name1.Length)
        );
    }
    private IEnumerator DialogueCoroutine2()
    {
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(Name2, Text2, Name2.Length)
        );
    }
    private IEnumerator DialogueCoroutine3()
    {
        string s1 = "日记本";
        string s3 = "你使用了第三页日记";
        string[] strings1 = {s1};
        string[] strings2 = {s3};

        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(Name3, Text3, Name3.Length)
        );

        ScreenEffectManager.Instance.BlackscreenText("翻看着自己的日记，不知不觉中就困了下来", 1, 1 , 1, 1, 1);

        yield return new WaitForSeconds(5f);

        yield return StartCoroutine(
           DialogueBox.Instance.SetDialogueBox(Name4, Text4, Name4.Length)
       );
    }

    private IEnumerator FirstDialogue()
    {
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(Name0, Text0, Name0.Length)
        );
    }
}
