using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PasswordDoorInteractable : MonoBehaviour, IInteractable
{
    public AudioSourcePool audioPool;
    [SerializeField] AudioClip clipOpen;
    [SerializeField] AudioClip clipClose;
    [SerializeField] AudioClip clipLocked;

    [Header("首次对话框标题/文本")]
    [SerializeField] string[] Name1;
    [SerializeField] string[] Text1;
    [Header("密码正确对话框标题/文本")]
    [SerializeField] string[] Name2;
    [SerializeField] string[] Text2;

    public Collider2D Collider { get; private set; }
    private Transform open;
    private Transform close;
    public bool isClosed = true;
    public bool isLocked = false;
    public bool isFirst = true;
    public void Awake()
    {
        Collider = GetComponent<Collider2D>();
        if (!Collider)
        {
            Debug.LogWarning("没有碰撞箱");
        }
        open = transform.GetChild(0);
        close = transform.GetChild(1);
        open.gameObject.SetActive(false);
        close.gameObject.SetActive(true);
    }
    public void Start()
    {
        audioPool = FindFirstObjectByType<AudioSourcePool>();
    }
    public void Interact(PlayerInteractor player)
    {
        if (!isLocked)
        {
            if (isClosed)
            {
                Debug.Log("Open");
                audioPool.PlaySound(clipOpen, AudioSourcePool.SfxId.FlashOn);
                open.gameObject.SetActive(true);
                close.gameObject.SetActive(false);
                isClosed = false;
                Collider.isTrigger = true;
            }
            else
            {
                Debug.Log("Close");
                audioPool.PlaySound(clipClose, AudioSourcePool.SfxId.FlashOff);
                open.gameObject.SetActive(false);
                close.gameObject.SetActive(true);
                isClosed = true;
                Collider.isTrigger = false;
            }
        }
        else
        {
            if (isFirst)
            {
                audioPool.PlaySound(clipLocked, AudioSourcePool.SfxId.DoorLocked);
                StartCoroutine(InteractCoroutine());
                isFirst = false;
            }
            else
            {
                DecodePanelManager.Instance.StartDecode("1919" ,Test );
            }
        }
    }
    
    private IEnumerator InteractCoroutine()
    {
        Debug.Log("进入对话框协程");
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(Name1, Text1, Name1.Length)
        );
    }

    public void Test()//密码正确时执行
    {
        StartCoroutine(DecodeTrue());
    }
    private IEnumerator DecodeTrue()
    {
        //没收集到道具对话框
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(Name2, Text2, Name2.Length)
        );
        isLocked = false;
    }
}
