using System.Collections;
using System.Collections.Generic;
using System.Net.Http.Headers;
using UnityEngine;

/*
2. **床头柜（主角房间）**：
	- 没摆上全家福时
	- 无全家福->”全家福不见了“；
	- 有全家福->摆上全家福，视角拉近，放对应文本。
	- 摆上全家福时
	- 视角拉近，放对应文本。
*/
public class NightstandInteractable : MonoBehaviour,IInteractable
{
    public Collider2D Collider { get; private set; }
    public GameObject photo;

    private bool haveFamilyPhoto = false;
    public bool haveSubmitFamilyPhoto = false;

    public bool isFirst = true;
    public void Awake()
    {
        photo.SetActive(false); 
        gameObject.layer = LayerMask.NameToLayer("Interactable");
        Collider = GetComponent<Collider2D>();
    }

    public void Interact(PlayerInteractor player)
    {
        if(isFirst) //这个用于学习桌子的判断
        {
            isFirst = false;
            StartCoroutine(WithoutPhotoDialogue()); //背包没全家福就提示去找
        }
        if(!haveSubmitFamilyPhoto) //如果没有提交过全家福
        {
            foreach (GameObject FamilyPhoto in BackPackUI.Instance.backPackItems) //查找是否有全家福
            {
                if(FamilyPhoto.name == "FamilyPhoto")
                {
                    haveFamilyPhoto = true;
                }
            }

            if(!haveFamilyPhoto)
            {

                StartCoroutine(WithoutPhotoDialogue()); //背包没全家福就提示去找
            }
            else
            {
                BackPackManager.Instance.SubmitItem("FamilyPhoto" , SubmitPhoto); //背包有全家福就让提交

            }
        }
        else
        {
            StartCoroutine(HavePhotoDialogue());
        }
        
    }

    private IEnumerator WithoutPhotoDialogue()
    {
        string s1 = "主角";
        string s2 = "全家福不见了？！";
        string s3 = "我弄丢的吗？我吗？";
        string s4= "对不起对不起对不起对不起对不起……";
        string s5 = "不对！明明上次进来的时候还在的呀！";
        string s6 = "大概6个月前？父母还没开始长期出差的时候？";
        string s7 = "。。。";
        string s8 = "说不定他们走的时候放到衣柜上面的那一层了";
        string s9 = "找到了之后就吧全家福摆起来吧";
        string[] strings1 = {s1,s1,s1,s1,s1,s1,s1,s1};
        string[] strings2 = {s2,s3,s4,s5,s6,s7,s8,s9};
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(strings1, strings2, 8)
        );
    }

    private void SubmitPhoto()
    {
        StartCoroutine(SubmitPhotoDialogue());
    }

    private IEnumerator SubmitPhotoDialogue()
    {
        string s1 = "";
        string s2 = "尝试摆放全家福";
        string[] strings1 = {s1};
        string[] strings2 = {s2};
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(strings1, strings2, 1)
        );
        ScreenEffectManager.Instance.BlackscreenText("左左右右微调了很多次之后放弃追求完美摆放了", 1, 1 , 1, 1, 1);
        yield return new WaitForSecondsRealtime(4);

        //视角拉进占位

        yield return StartCoroutine(HavePhotoDialogue());
        haveSubmitFamilyPhoto = true;

    }

    private IEnumerator HavePhotoDialogue()
    {
        string s1 = "全家福";
        string s2 = "把全家福摆上了";
        string s3 = "那接下来。。。";
        string s4 = "只能写作业了吧(;_;)";
        string[] strings1 = {s1, s1, s1};
        string[] strings2 = {s2, s3, s4};
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(strings1, strings2, 3)
        );
        photo.SetActive(true);
    }




}
