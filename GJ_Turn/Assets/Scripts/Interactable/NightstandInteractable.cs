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

    private bool haveFamilyPhoto = false;
    private bool haveSubmitFamilyPhoto = false;
    public void Awake()
    {
        gameObject.layer = LayerMask.NameToLayer("Interactable");
        Collider = GetComponent<Collider2D>();
    }

    public void Interact(PlayerInteractor player)
    {
        if(!haveSubmitFamilyPhoto) //如果没有提交过全家福
        {
            foreach (GameObject FamilyPhoto in BackPackUI.Instance.backPackItems) //查找是否有全家福
            {
                if(FamilyPhoto.name == "familyPhoto")
                {
                    haveFamilyPhoto = true;
                }
            }

            if(!haveFamilyPhoto)
            {
                StartCoroutine(WithoutPhotoDialogue());
            }
            else
            {
                BackPackManager.Instance.SubmitItem("familyPhoto" , SubmitPhoto);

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

    }

    private IEnumerator HavePhotoDialogue()
    {
        string s1 = "全家福";
        string s2 = "这份全家福看着心里暖暖的（具体文案没给我后面再加）";
        string[] strings1 = {s1};
        string[] strings2 = {s2};
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(strings1, strings2, 1)
        );
    }




}
