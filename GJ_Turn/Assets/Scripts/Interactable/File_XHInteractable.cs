using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*
1. **虚化文件夹**：
		- 密码面板->输入密码（密码面板详见“密码面板”）
		- 正确：文件夹销毁->对话框“日记页真的在里面啊"->原地出现日记页
*/
public class File_XHInteractable : MonoBehaviour,IInteractable
{
    public Collider2D Collider { get; private set; }

    //掉落的日记页
    public GameObject diaryPage;
    public void Awake()
    {
        gameObject.layer = LayerMask.NameToLayer("Interactable");
        Collider = GetComponent<Collider2D>();
        diaryPage.SetActive(false);
    }
    public void Interact(PlayerInteractor player)
    {
        
        DecodePanelManager.Instance.StartDecode("0721" ,Test );
        
    }
    public void Test()
    {
        StartCoroutine(DecodeTrue());
    }

    //密码正确
    private IEnumerator DecodeTrue()
    {
        string s1 = "日记页";
        string s3 = "文件夹里翻出了小学作文、中学奖状、以及一页日记";
        string[] strings1 = {s1};
        string[] strings2 = {s3};
        //没收集到道具对话框
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(strings1, strings2, 1)
        );
        diaryPage.SetActive(true);
        Destroy(gameObject);
    }
}
