using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NotebookInteractable : MonoBehaviour , IInteractable
{
    [SerializeField] string[] Names { get; }
    [SerializeField] string[] Texts { get; }

    public Collider2D Collider { get; private set; }
    public void Awake()
    {
        //gameObject.layer = LayerMask.NameToLayer("Interactable");
        Collider = GetComponent<Collider2D>();
        /*
        实现原理：
        BackPackManager.Instance.isSubmitting = true; //设置为提交状态
        BackPackManager.Instance.OpenBackPack();  //打开背包
        SubmitBotton.Instance.checkName = "钥匙"; //将要比较的名字写在这
        SubmitBotton.Instance.onConfirm = Test; //将提交成功后要执行的函数写在这
        */
    }
    public void Interact(PlayerInteractor player)
    {
        BackPackManager.Instance.SubmitItem("钥匙", TrySubmit);
        /*
        实现原理：
        BackPackManager.Instance.isSubmitting = true; //设置为提交状态
        BackPackManager.Instance.OpenBackPack();  //打开背包
        SubmitBotton.Instance.checkName = "钥匙"; //将要比较的名字写在这
        SubmitBotton.Instance.onConfirm = Test; //将提交成功后要执行的函数写在这
        */
    }
    public void TrySubmit() //简单的测试函数
    {
        StartCoroutine(InteractCoroutine());

    }
    private IEnumerator InteractCoroutine()
    {
        Debug.Log("触发接口了");
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(Names, Texts, Names.Length)
        );
        this.gameObject.SetActive(false);
    }
}
