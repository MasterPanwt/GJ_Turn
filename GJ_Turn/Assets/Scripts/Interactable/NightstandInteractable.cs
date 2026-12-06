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

    public GameObject familyPhoto;
    public void Awake()
    {
        photo.SetActive(false); 
        gameObject.layer = LayerMask.NameToLayer("Interactable");
        Collider = GetComponent<Collider2D>();
        familyPhoto.SetActive(false);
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
        string s1 = "床头柜";
        string s2 = "全家福不见了";
        string[] strings1 = {s1};
        string[] strings2 = {s2};
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(strings1, strings2, 1)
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
        ScreenEffectManager.Instance.BlackscreenText("将全家福挂上去", 1, 1 , 1, 1, 1);
        yield return new WaitForSecondsRealtime(4);

        //视角拉进占位

        yield return StartCoroutine(HavePhotoDialogue());
        haveSubmitFamilyPhoto = true;
        familyPhoto.SetActive(true);

    }

    private IEnumerator HavePhotoDialogue()
    {
        string s1 = "全家福";
        string s2 = "总算是把全家福挂上了，感觉好像做了一堆没什么意义的事情";
        string[] strings1 = {s1};
        string[] strings2 = {s2};
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(strings1, strings2, 1)
        );
        photo.SetActive(true);
    }




}
