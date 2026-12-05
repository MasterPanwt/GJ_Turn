using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class SwitchInteractable : MonoBehaviour, IInteractable
{
    [SerializeField]private float duck = 0.1f;//黑暗度
    [SerializeField] private float bright = 1f;//明亮度

    public AudioSourcePool audioPool;//音效
    [SerializeField] AudioClip clipOpen;
    [SerializeField] AudioClip clipClose;

    [Header("首次对话标题/文本")]
    [SerializeField] string[] Name;
    [SerializeField] string[] Text;

    public bool isLightOn = true;
    public bool isLocked = false;
    private bool isInteracted = false;

    public Light2D globalLight;
    public Collider2D Collider { get; private set; }

 
    
    //初始化
    public void Awake()
    {
        gameObject.layer = LayerMask.NameToLayer("Interactable");

        Collider = GetComponent<Collider2D>();
        if (Collider == null) { Debug.LogWarning($"{name}碰撞体", this); }

        globalLight = GetComponentInChildren<Light2D>();
        if (globalLight == null) { Debug.LogWarning("没有找到全局光照"); }
    }
    public void Start()
    {
        audioPool = FindFirstObjectByType<AudioSourcePool>();
        if (!isLightOn) globalLight.intensity = 0f;
        else globalLight.intensity = 0.8f;
    }
    public void Interact(PlayerInteractor player)
    {
        //循环开关灯
        if (!isLocked)
        {
            if (isLightOn)
            {
                audioPool.PlaySound(clipOpen, AudioSourcePool.SfxId.DoorOpen);
                globalLight.intensity = duck;
                isLightOn = false;
            }
            else
            {
                audioPool.PlaySound(clipClose, AudioSourcePool.SfxId.DoorLocked);
                globalLight.intensity = bright;
                isLightOn = true;
            }
        }
        else
        {
            if (isInteracted)
            {
                audioPool.PlaySound(clipOpen, AudioSourcePool.SfxId.DoorOpen);
            }
            else
            {
                StartCoroutine(InteractCoroutine(Name, Text));
                audioPool.PlaySound(clipOpen, AudioSourcePool.SfxId.DoorOpen);
                isInteracted = true;
            }

        }
    }
    private IEnumerator InteractCoroutine(string[] Name, string[] Text)
    {
        Debug.Log("进入对话框协程");
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(Name, Text, Name.Length)
        );
    }
}
