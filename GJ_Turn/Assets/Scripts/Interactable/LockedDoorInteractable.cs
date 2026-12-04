using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class LockedDoorInteractable : MonoBehaviour, IInteractable
{
    public AudioSourcePool audioPool;
    [SerializeField] AudioClip clipOpen;
    [SerializeField] AudioClip clipClose;
    [SerializeField] AudioClip clipLocked;

    [Header("提交前对话框标题/文本")]
    [SerializeField] string[] Name1;//交互前文本
    [SerializeField] string[] Text1;

    [Header("提交后对话框标题/文本")]
    [SerializeField] string[] Name2;//交互后文本
    [SerializeField] string[] Text2;
    public Collider2D Collider { get; private set; }
    private Transform open;
    private Transform close;
    public bool isClosed = true;
    public bool isLocked = false;

    private int n = 0;//交互次数计数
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
            switch (n)
            {
                case 0:
                    StartCoroutine(InteractCoroutine());
                    break;
                case 1:
                    BackPackManager.Instance.SubmitItem("Key", Decode1);
                    break;
                default:
                    break;
            }
            audioPool.PlaySound(clipLocked, AudioSourcePool.SfxId.DoorLocked);
        }
    }
  
    private void Decode1()
    {
        n++;
        isLocked = false;
        StartCoroutine(InteractCoroutine1());
    }
    private IEnumerator InteractCoroutine()
    {
        n++;
        Debug.Log("进入对话框协程");
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(Name1, Text1, Name1.Length)
        );
    }
    private IEnumerator InteractCoroutine1()
    {
        Debug.Log("进入对话框协程");
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(Name2, Text2, Name2.Length)
        );
    }
}
