using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BatteryPickUp : MonoBehaviour, IInteractable
{
    public AudioSourcePool audioPool;
    [SerializeField] AudioClip clipPick;//音频
    public Collider2D Collider { get; private set; }
    private FlashController fc;
    [SerializeField] string[] NameHasBattery;
    [SerializeField] string[] TextHasBattery;
    [SerializeField] string[] NameNoBattery;
    [SerializeField] string[] TextNoBattery;
    public void Awake()
    {
        gameObject.layer = LayerMask.NameToLayer("Interactable");
        Debug.Log("PickUp组件可以用");
        Collider = GetComponent<Collider2D>();
    }
    public void Start()
    {
        audioPool = AudioSourcePool.Instance;
        fc = PlayerController.Instance.GetComponentInChildren<FlashController>();
    }
    public void Interact(PlayerInteractor player)
    {
        Debug.Log(name + "触发了电池拾取交互");
        audioPool.PlaySound(clipPick, AudioSourcePool.SfxId.Pick);
        StartCoroutine(InteractCoroutine());
    }
    private IEnumerator InteractCoroutine()
    {
        Debug.Log("触发接口了");
        if (fc.batteryCnt == 0)
        {
            fc.batteryCnt = 3;
            EnergyUI.Instance.ChangeEnergy(fc.batteryCnt);
            yield return StartCoroutine(
                DialogueBox.Instance.SetDialogueBox(NameNoBattery, TextNoBattery, NameNoBattery.Length)
            );
            Destroy(gameObject);
        }
        else
        {
            yield return StartCoroutine(
                DialogueBox.Instance.SetDialogueBox(NameHasBattery, TextHasBattery, NameHasBattery.Length)
            );
            BackPackUI.Instance.SetItem(this.gameObject); //包含Destroy(gameObject);
        }
    }
}