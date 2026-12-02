using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LivingDoorInteractable : MonoBehaviour, IInteractable
{
    public AudioSourcePool audioPool;
    [SerializeField] AudioClip clipOpen;
    [SerializeField] AudioClip clipClose;
    [SerializeField] AudioClip clipLocked;

    [Header("对话框标题/文本")]
    [SerializeField] string[] Name;
    [SerializeField] string[] Text;
    public Collider2D Collider { get; private set; }
    private Transform open;
    private Transform close;
    private bool isClosed = true;
    [HideInInspector] public bool isLocked = false;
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
            audioPool.PlaySound(clipLocked, AudioSourcePool.SfxId.DoorLocked);
            StartCoroutine(InteractCoroutine());
        }
    }
    private IEnumerator InteractCoroutine()
    {
        Debug.Log("进入对话框协程");
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(Name, Text, Name.Length)
        );
    }
}
