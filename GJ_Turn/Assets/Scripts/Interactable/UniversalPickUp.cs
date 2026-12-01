using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UniversalPickUp : MonoBehaviour, IInteractable
{
    public Collider2D Collider { get; private set; }
    [SerializeField] string[] Name;
    [SerializeField] string[] Text;
    public void Awake()
    {
        gameObject.layer = LayerMask.NameToLayer("Interactable");
        Debug.Log("PickUp组件可以用");
        Collider = GetComponent<Collider2D>();
    }
    public void Interact(PlayerInteractor player)
    {

        StartCoroutine(InteractCoroutine());

    }
    private IEnumerator InteractCoroutine()
    {
        Debug.Log("触发接口了");
        yield return StartCoroutine(
            DialogueBox.Instance.SetDialogueBox(Name, Text, Name.Length)
        );
        BackPackUI.Instance.SetItem(this.gameObject); //包含Destroy(gameObject);
    }
}
