using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//解密箱
/*
1. **谜题盒**：
		- 要求提交谜题碎片×3。
		- 提交完后：
			- 黑屏+中间显示”解了一段时间谜题“->
			- 钥匙出现在谜题盒处，谜题盒消失。（钥匙可拾取）
*/

public class DecodeBoxInteractable : MonoBehaviour, IInteractable
{

    public Collider2D Collider { get; private set; }

    private int n ;

    public GameObject key; //盒子消失后出现的钥匙
    private void Awake()
    {
        gameObject.layer = LayerMask.NameToLayer("Interactable");
        Collider = GetComponent<Collider2D>();
        key.SetActive(false);
        n = 0;
    }
    public void Interact(PlayerInteractor player)
    {
        switch(n)
        {
            case 0 :
            BackPackManager.Instance.SubmitItem("谜题部件" , Decode1);
            break;
            case 1 :
            BackPackManager.Instance.SubmitItem("谜题部件" , Decode2);
            break;
            case 2 :
            BackPackManager.Instance.SubmitItem("谜题部件" , Decode3);
            break;
        }
    }
    private void Decode1() 
    {
        BackPackManager.Instance.SubmitItem("谜题部件" , Decode2);
        n ++;
        StartCoroutine(InteractCoroutine1());
    }
    private void Decode2() 
    {
        BackPackManager.Instance.SubmitItem("谜题部件" , Decode3);
        n ++;
        
        StartCoroutine(InteractCoroutine2());
    }
    private void Decode3() 
    {
        StartCoroutine(InteractCoroutine3());
        n ++;
    }
    private IEnumerator InteractCoroutine1()
    {
        string s1 = "谜题盒";
        string s3 = "放入了第一块碎片";
        string[] strings1 = {s1};
        string[] strings2 = {s3};
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(strings1, strings2, 1)
        );
    }
    private IEnumerator InteractCoroutine2()
    {
        string s1 = "谜题盒";
        string s3 = "放入了第二块碎片";
        string[] strings1 = {s1};
        string[] strings2 = {s3};
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(strings1, strings2, 1)
        );
    }
    private IEnumerator InteractCoroutine3()
    {
        string s1 = "谜题盒";
        string s3 = "放入了第三块碎片";
        string[] strings1 = {s1};
        string[] strings2 = {s3};

        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(strings1, strings2, 1)
        );

        ScreenEffectManager.Instance.BlackscreenText("解了一会密", 1, 2 , 1, 3, 4);

        gameObject.SetActive(false);
        key.SetActive(true);
    }
}
