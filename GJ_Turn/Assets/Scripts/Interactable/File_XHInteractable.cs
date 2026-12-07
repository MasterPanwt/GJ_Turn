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

    [Header("初见")]
    [SerializeField] string[] Name0;
    [SerializeField] string[] Text0;

    [Header("成功")]
    [SerializeField] string[] Name1;
    [SerializeField] string[] Text1;

    private bool isFirst = true;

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
        if (isFirst)
        {
            StartCoroutine(FirstDialogue());
            isFirst = false;
        }
        else
        {
            DecodePanelManager.Instance.StartDecode("0721", Test);
        }
        
    }

    private IEnumerator FirstDialogue()
    {
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(Name0, Text0, Name0.Length)
        );
    }
    public void Test()
    {
        StartCoroutine(DecodeTrue());
    }

    //密码正确
    private IEnumerator DecodeTrue()
    {
        
        //没收集到道具对话框
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(Name1, Text1, Name1.Length)
        );
        diaryPage.SetActive(true);
        Destroy(gameObject);
    }
}
