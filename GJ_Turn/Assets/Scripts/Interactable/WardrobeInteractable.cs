using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/*
4. **衣柜（父母房间）**
	- 未提交梯子：1. “上面有个储物箱，全家福会在里面吗” 2.“有点高呢，没有梯子就上不去”3. ”梯子好像在储物间“
	- 提交梯子
		- 渐变黑屏再亮屏+中间显示”爬上梯子翻找了一番“->
		- 梯子摆在衣柜上，主角到梯子上->
		- 对话框显示相应文本->
		- 再黑屏一次位移到地面，梯子留在原地。
	- 已提交：
		- “上面没什么东西了”
*/
public class WardrobeInteractable : MonoBehaviour,IInteractable
{
    public Collider2D Collider { get; private set; }
    //public GameObject ladder;

    public bool isFirst = true; 
    private bool haveSubmitLadder = false; //提及过梯子
    private bool haveLadder = false; //有梯子

    public GameObject familyPhoto;
    public GameObject ladder;

    public void Awake()
    {
        gameObject.layer = LayerMask.NameToLayer("Interactable");
        Collider = GetComponent<Collider2D>();
        familyPhoto.SetActive(false);
        ladder.SetActive(false);
    }

    public void Interact(PlayerInteractor player)
    {
        if(isFirst) //说明可能有全家福，并且给梯子脚本用
        {
            StartCoroutine(WithoutLadderDialogue()); //背包没全家福就提示去找梯子
            isFirst = false;
        }
        if(!haveSubmitLadder) //如果没有提交过全家福
        {
            foreach (GameObject FamilyPhoto in BackPackUI.Instance.backPackItems) //查找是否背包有梯子
            {
                if(FamilyPhoto.name == "ladder")
                {
                    haveLadder = true;
                }
            }

            if(!haveLadder)
            {
                StartCoroutine(WithoutLadderDialogue()); //背包没梯子就提示去找梯子
            }
            else
            {
                BackPackManager.Instance.SubmitItem("ladder" , Submit); //背包有梯子就让提交

            }
        }
        else
        {
            StartCoroutine(AfterSubmitLadderDialogue());
        }

    }
    private IEnumerator WithoutLadderDialogue() //没有梯子
    {
        string name_1 = "主角";
        string Text_2 = "上层。。好、好高";
        string Text_3 = "没有梯子就够不到吗。。。";
        string Text_4 = "没长到2m高(T_T)真是对不起";
        string[] strings1 = {name_1,name_1,name_1};
        string[] strings2 = {Text_2,Text_3,Text_4};
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(strings1, strings2, 3)
        );
    }

    private IEnumerator AfterSubmitLadderDialogue() //提交梯子后
    {
        string s1 = "衣柜";
        string s2 = "...";
        string[] strings1 = {s1};
        string[] strings2 = {s2};
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(strings1, strings2, 1)
        );
    }
    public void Submit() //提交梯子时
    {
        StartCoroutine(SubmitLadder());
        haveSubmitLadder = true;
    }
    
    public IEnumerator SubmitLadder()
    {
        /*
        - 提交梯子
            - 渐变黑屏再亮屏+中间显示”爬上梯子翻找了一番“->
            - 梯子摆在衣柜上，主角到梯子上->
            - 对话框显示相应文本->
            - 再黑屏一次位移到地面，梯子留在原地。
        */
        ScreenEffectManager.Instance.BlackscreenText("爬上梯子努力翻找了一番...", 1, 1 , 1, 1, 1);
        
        yield return new WaitForSecondsRealtime(5);
        ladder.SetActive(true);
        //画面更新函数占位
        string s1 = "主角";
        string s2 = "居然真的在上面";
        string s3 = "运气真——不对，我的推理能力真是令人感到恐惧。。。";
        string[] strings1 = {s1, s1};
        string[] strings2 = {s2, s3};
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(strings1, strings2, 2)
        );
        familyPhoto.SetActive(true);
    }
}
