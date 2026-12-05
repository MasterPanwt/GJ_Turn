using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/*
3. **学习桌（主角房间）**:
	- 没有提交全家福
		- 对话框：”可以晚点再学习，先找全家福吧“
	- 已提交全家福：
		- 对话框”今天没什么事情做，先谢谢作业吧“
		- 渐变黑屏+播放音频+中间显示”学习了一段时间“->
		- 等3s左右->
		- 屏幕亮起->
		- 对话框：学得有点困了，先睡觉吧。
*/
public class DeskInteractable : MonoBehaviour,IInteractable
{
    public GameObject Nightstand; //获取脚本，判断是否提交全家福,将放全家福的床头柜放入

    public BedInteractable bed;

    public Collider2D Collider { get; private set; }

    public void Awake()
    {
        gameObject.layer = LayerMask.NameToLayer("Interactable");
        Collider = GetComponent<Collider2D>();
    }

    public void Interact(PlayerInteractor player)
    {
        if(Nightstand.GetComponent<NightstandInteractable>().isFirst)//是否已经知道全家福没了
        {
            //如果没有交互过，就说还有些事没做
            StartCoroutine(WithoutKnowPhotoDialogue()); 
        }
        else //已经知道全家福没了
        {
            if(Nightstand.GetComponent<NightstandInteractable>().haveSubmitFamilyPhoto) //提交过全家福
            {
                //写作业
                StartCoroutine(AfterSubmitPhoto()); 
            }
            else
            {
                //还是去找全家福吧
                StartCoroutine(BeforeSubmitPhoto());
            }
        }
    }

    //如果没有交互过，就说还有些事没做
    private IEnumerator WithoutKnowPhotoDialogue() //不知道全家福的事
    {
        string s1 = "书桌";
        string s2 = "我以前这时候都是在写作业";
        string[] strings1 = {s1};
        string[] strings2 = {s2};
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(strings1, strings2, 1)
        );
    }
    //提交后的交互 ： 写作业
    private IEnumerator AfterSubmitPhoto()
    {
        string s1 = "书桌";
        string s2 = "今天没什么事了，写写作业吧";
        string[] strings1 = {s1};
        string[] strings2 = {s2};
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(strings1, strings2, 1)
        );
        ScreenEffectManager.Instance.BlackscreenText("写了一段时间作业", 1, 1 , 1, 1, 1);
        yield return new WaitForSecondsRealtime(4);        
        bed.canFinish = true;
    }



    private IEnumerator BeforeSubmitPhoto()
    {
        string s1 = "书桌";
        string s2 = "全家福不见了，我还是先去找找全家福吧";
        string[] strings1 = {s1};
        string[] strings2 = {s2};
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(strings1, strings2, 1)
        );


    }

}
