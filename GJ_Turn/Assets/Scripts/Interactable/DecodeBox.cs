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

public class DecodeBox : MonoBehaviour, IInteractable
{

    public Collider2D Collider { get; private set; }

    private int n ;

    public GameObject key;
    private void Awake()
    {
        gameObject.layer = LayerMask.NameToLayer("Interactable");
        Collider = GetComponent<Collider2D>();
        key.SetActive(false);
        n = 0;
    }
    public void Interact(PlayerInteractor player)
    {
        SubmitBotton.Instance.isSubmitOBJs = true ; //将提交状态设置为多物品模式，再最后一个函数记得设置回去
        switch(n)
        {
            case 0 :
            BackPackManager.Instance.SubmitItem("钥匙" , Decode1);
            break;
            case 1 :
            BackPackManager.Instance.SubmitItem("钥匙" , Decode2);
            break;
            case 2 :
            BackPackManager.Instance.SubmitItem("钥匙" , decode3);
            break;
        }
    }
    private void Decode1() 
    {
        BackPackManager.Instance.SubmitItem("钥匙" , Decode2);
        n ++;
        StartCoroutine(InteractCoroutine1());
    }
    private void Decode2() 
    {
        BackPackManager.Instance.SubmitItem("钥匙" , decode3);
        n ++;
        
        StartCoroutine(InteractCoroutine2());
    }
    private void decode3() 
    {
        StartCoroutine(InteractCoroutine3());
        n ++;
        SubmitBotton.Instance.isSubmitOBJs = false ; //提交状态设置回去
    }
    private IEnumerator InteractCoroutine1()
    {
        string s1 = "门";
        string s3 = "你使用了第一把钥匙";
        string[] strings1 = {s1};
        string[] strings2 = {s3};
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(strings1, strings2, 1)
        );
    }
    private IEnumerator InteractCoroutine2()
    {
        string s1 = "门";
        string s3 = "你使用了第二把钥匙";
        string[] strings1 = {s1};
        string[] strings2 = {s3};
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(strings1, strings2, 1)
        );
    }
    private IEnumerator InteractCoroutine3()
    {
        string s1 = "门";
        string s3 = "你使用了第三把钥匙";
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
