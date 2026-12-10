using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class End : MonoBehaviour,IInteractable
{
    public Collider2D Collider { get; private set; }

    [Header("结束对话框语")]
    [SerializeField] string[] name1;
    [SerializeField] string[] text1;

    [Header("结束黑屏上的文字")]
    [SerializeField] string endText;

    void Awake()
    {
        gameObject.layer = LayerMask.NameToLayer("Interactable");
        //Collider = GetComponent<Collider2D>();
    }


    public void Interact(PlayerInteractor player)
    {
        StartCoroutine(EndDialogue());

    }

    private IEnumerator EndDialogue()
    {
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(name1, text1, name1.Length)
        );
        ScreenEffectManager.Instance.BlackscreenText(endText, 1, 2 , 1, 3, 4);
        yield return new WaitForSeconds(5);
        
        PauseMenu.Instance.ReloadGame();
    }

}
