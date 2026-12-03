using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PopItemsInteractable : MonoBehaviour, IInteractable
{
    public AudioSourcePool audioPool;
    [SerializeField] AudioClip clipInteract;

    [Header("初次对话框标题/文本")]
    [SerializeField] string[] Name1;
    [SerializeField] string[] Text1;
    [Header("非初次对话框标题/文本")]
    [SerializeField] string[] Name2;
    [SerializeField] string[] Text2;
    public Collider2D Collider { get; private set; }

    private Item item;
    private bool isInteracted = false;
    public void Awake()
    {
        //gameObject.layer = LayerMask.NameToLayer("Interactable");
        Collider = GetComponent<Collider2D>();
        if (!Collider)
        {
            Debug.LogWarning("没有碰撞箱");
        }

        item = GetComponentInChildren<Item>();
    }
    public void Start()
    {
        audioPool = FindFirstObjectByType<AudioSourcePool>();
        item.gameObject.SetActive(false);
    }
    public void Interact(PlayerInteractor player)
    {
        if(!isInteracted)
        {
            audioPool.PlaySound(clipInteract, AudioSourcePool.SfxId.Pick);
            StartCoroutine(InteractCoroutine(Name1, Text1));
            isInteracted = true;
        }
        else
        {
            audioPool.PlaySound(clipInteract, AudioSourcePool.SfxId.Pick);
            StartCoroutine(InteractCoroutine(Name2, Text2));
        }
    }
    private IEnumerator InteractCoroutine(string[] Name, string[] Text)
    {
        Debug.Log("进入对话框协程");
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(Name, Text, Name.Length)
        );
        if (item != null)
        {
            item.gameObject.SetActive(true);
        }
    }
}
