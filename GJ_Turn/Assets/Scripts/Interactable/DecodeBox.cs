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
    public void Awake()
    {
        gameObject.layer = LayerMask.NameToLayer("Interactable");
        Collider = GetComponent<Collider2D>();
    }
    public void Interact(PlayerInteractor player)
    {
        BackPackManager.Instance.SubmitItem("钥匙1" , Test);
        
    }
    public void Test() 
    {
        BackPackManager.Instance.SubmitItem("钥匙2" , Test1);
        Debug.Log("测试一触发");
        //StartCoroutine(InteractCoroutine());
        
    }
    public void Test1() 
    {
        BackPackManager.Instance.SubmitItem("钥匙3" , Test2);
        //StartCoroutine(InteractCoroutine());
        Debug.Log("测试二触发");

        
    }
    public void Test2() 
    {
        Debug.Log("测试三触发");
        gameObject.SetActive(false);
    }
    private IEnumerator InteractCoroutine()
    {
        Debug.Log("触发接口了");
        string s1 = "物品名：钥匙";
        string s2 = "物品名：门";
        string s3 = "这个可以用来开门";
        string s4 = "这个可以需要用钥匙打开";
        string[] strings1 = {s1,s2};
        string[] strings2 = {s3,s4};
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(strings1, strings2, 2)
        );
        //this.gameObject.SetActive(false);
    }
}
