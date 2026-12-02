using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestDecode : MonoBehaviour,IInteractable
{
    public Collider2D Collider { get; private set; }
    public void Awake()
    {
        gameObject.layer = LayerMask.NameToLayer("Interactable");
        Debug.Log("PickUp组件可以用");
        Collider = GetComponent<Collider2D>();
    }
    public void Interact(PlayerInteractor player)
    {
        
        DecodePanelManager.Instance.StartDecode("0721" ,Test );
        
    }
    public void Test()
    {
        gameObject.SetActive(false);
    }
}
