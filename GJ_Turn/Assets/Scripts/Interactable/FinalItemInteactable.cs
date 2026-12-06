using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FinalItemInteactable : MonoBehaviour,IInteractable
{
    [SerializeField] AudioClip clipPick;//音频
    public Collider2D Collider { get; private set; }
    [Header("不知道宝箱要用时对话框标题/文本")]
    [SerializeField] string[] Name1;
    [SerializeField] string[] Text1;
    [Header("知道宝箱要用时对话框标题/文本")]
    [SerializeField] string[] Name2;
    [SerializeField] string[] Text2;

    public GameObject finalMechine ;//衣柜用来判断是否要拿起梯子
    public void Awake()
    {
        gameObject.layer = LayerMask.NameToLayer("Interactable");
        Collider = GetComponent<Collider2D>();
    }
    public void Interact(PlayerInteractor player)
    {
        if(finalMechine.GetComponent<FinalMechineInteractable>().isFirst)
        {
            StartCoroutine(BeforeKnowFinalMechineDialogue());
        }
        else
        {
            StartCoroutine(KnowFinalMechineDialogue());
        }
        AudioSourcePool.Instance.PlaySound(clipPick, AudioSourcePool.SfxId.Pick);
    }

    //不知道衣柜要用时的交互，即不能拿起来
    private IEnumerator BeforeKnowFinalMechineDialogue()
    {
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(Name1, Text1, Name1.Length)
        );
    }

    //知道衣柜后的交互，能拿起来
    private IEnumerator KnowFinalMechineDialogue()
    {
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(Name2, Text2, Name2.Length)
        );
        BackPackUI.Instance.SetItem(this.gameObject , false); 
    }
}
