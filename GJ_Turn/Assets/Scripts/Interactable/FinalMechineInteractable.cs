using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/*
1. 第一次触碰前：
	- 全家福、日记本不可拾取，有对话
2. 第一次触碰时：
	- 提示要提交自己幸福的证据？存在的证据？之类的
3. 第一次触碰之后：
	- 交互弹出提交面板
	- 要求提交日记本和全家福
4. 提交完成后
	- 渐白屏->
	- 转到最后一个场景->
	- 屏幕恢复+起床音频+对话框
*/
public class FinalMechineInteractable : MonoBehaviour,IInteractable
{
    public Collider2D Collider { get; private set; }

     public bool canPickUpItem = false;

    public string LastRoom;

    public bool isFirst = true;

    public AudioClip wakeUpClip;
    [Header("第一次对话框内容")]

    [SerializeField] public string[] firstName; 
    [SerializeField] public string[] firstText; 
    [Header("提交日记后对话框内容")]

    [SerializeField] public string[] Name2; 
    [SerializeField] public string[] Text2; 
    [Header("提交全家福后的对话框内容")]

    [SerializeField] public string[] Name3; 
    [SerializeField] public string[] Text3; 
    [Header("起床对话框内容")]
    [SerializeField] public string[] Name4; 
    [SerializeField] public string[] Text4;

    private int n = 0 ;//记录以及提交了几件物品

    public void Start()
    {
        Collider = GetComponent<Collider2D>();
        //gameObject.layer = LayerMask.NameToLayer("Interactable");
    }

    public void Interact(PlayerInteractor player)
    {
        //提示要提交证据
        if(isFirst)
        {
            
            isFirst = false;
        }
        switch (n)
        {
            case 0 :
            StartCoroutine(Dialogue1()); 
            break;
            case 1 :
            BackPackManager.Instance.SubmitItem("familyPhoto" ,Interact2 );
            break;
        }

        
    }

    private IEnumerator Dialogue1()
    {
        yield return DialogueBox.Instance.SetDialogueBox(firstName,firstText,firstName.Length);
        BackPackManager.Instance.SubmitItem("notebook" , Interact1);
    }

    public void Interact1()
    {
        StartCoroutine(Dialogue2());
        n++;
    }

    private IEnumerator Dialogue2()
    {
        yield return DialogueBox.Instance.SetDialogueBox(Name2,Text2,Name2.Length);
        BackPackManager.Instance.SubmitItem("familyPhoto" ,Interact2 );
    }

    public void Interact2()
    {
        StartCoroutine(Dialogue3());
    }

    private IEnumerator Dialogue3()
    {
        yield return DialogueBox.Instance.SetDialogueBox(Name3,Text3,Name3.Length);
        //- 渐白屏->有bug
        //yield return ScreenEffectManager.Instance.ScreenFlash(1, 2,2);

        // - 屏幕恢复+起床音频+对话框
        AudioSourcePool.Instance.PlaySound(wakeUpClip,AudioSourcePool.SfxId.WakeUp,4);
	    // - 转到最后一个场景->
        SceneLoader.Instance.TransitionToScene(LastRoom, 4 , Name4 ,Text4);
    }
}
