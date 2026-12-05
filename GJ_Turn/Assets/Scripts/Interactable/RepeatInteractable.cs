using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RepeatInteractable : MonoBehaviour, IInteractable
{
    public AudioSourcePool audioPool;
    [SerializeField] AudioClip clipInteract;

    [Header("重复对话标题/文本")]
    [SerializeField] string[] Name;
    [SerializeField] string[] Text;

    public Collider2D Collider { get; private set; }
    public void Awake()
    {
        if (GetComponent<FadeController>() == null) { gameObject.layer = LayerMask.NameToLayer("Interactable"); }
        Collider = GetComponent<Collider2D>();
        if (!Collider)
        {
            Debug.LogWarning("没有碰撞箱");
        }
    }
    public void Start()
    {
        audioPool = FindFirstObjectByType<AudioSourcePool>();
    }
    public void Interact(PlayerInteractor player)
    {
        audioPool.PlaySound(clipInteract, AudioSourcePool.SfxId.Pick);
        StartCoroutine(InteractCoroutine(Name, Text));
    }
    private IEnumerator InteractCoroutine(string[] Name, string[] Text)
    {
        Debug.Log("进入对话框协程");
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(Name, Text, Name.Length)
        );
    }
}
