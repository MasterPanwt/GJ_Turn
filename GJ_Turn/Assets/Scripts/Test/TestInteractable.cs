using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestInteractable : MonoBehaviour, IInteractable
{
    //测试提交功能
    public Collider2D Collider { get; private set; }
    public void Awake()
    {
        gameObject.layer = LayerMask.NameToLayer("Interactable");
        Collider = GetComponent<Collider2D>();
    }
    public void Interact(PlayerInteractor player)
    {
        BackPackManager.Instance.SubmitItem("钥匙" , Test);
        /*
        实现原理：
        BackPackManager.Instance.isSubmitting = true; //设置为提交状态
        BackPackManager.Instance.OpenBackPack();  //打开背包
        SubmitBotton.Instance.checkName = "钥匙"; //将要比较的名字写在这
        SubmitBotton.Instance.onConfirm = Test; //将提交成功后要执行的函数写在这
        */
    }
    public void Test() //简单的测试函数
    {
        StartCoroutine(InteractCoroutine());
        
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
        this.gameObject.SetActive(false);
    }

}

