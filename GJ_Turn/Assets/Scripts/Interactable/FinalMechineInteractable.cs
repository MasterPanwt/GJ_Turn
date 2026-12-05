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

    public bool isFirst = true;

    [SerializeField] public string[] firstText; 
    [SerializeField] public string[] firstName; 

    [SerializeField] public string[] Text2; 
    [SerializeField] public string[] Name2; 

    [SerializeField] public string[] Text3; 
    [SerializeField] public string[] Name3; 

    public void Start()
    {
        Collider = GetComponent<Collider2D>();
        gameObject.layer = LayerMask.NameToLayer("Interactable");
    }

    public void Interact(PlayerInteractor player)
    {
        //提示要提交证据
        if(isFirst)
        {
            StartCoroutine(Dialogue1()); 
            isFirst = false;
        }
        else
        {
            StartCoroutine(Dialogue3()); 
        }
    }

    private IEnumerator Dialogue1()
    {
        yield return DialogueBox.Instance.SetDialogueBox(firstName,firstText,firstName.Length);
        BackPackManager.Instance.SubmitItem("日记" , Interact1);
    }

    public void Interact1()
    {
        StartCoroutine(Dialogue2());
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
    }
}
