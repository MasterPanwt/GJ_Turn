using System.Collections;
using System.Collections.Generic;
using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;

//这个脚本要挂在可以被拾取的物体上，用于记录这个物品在背包的状态，
//注意这个脚本没有交互接口仅提供数据保留，要交互请再写个Interactable脚本
public class Item : MonoBehaviour//, IInteractable
{
    [HideInInspector]
    public string ItemName ;
    public Collider2D Collider { get; private set; }
    [Header("物品简介")]
    [TextArea(3,4)] 
    public string Data ;

    [HideInInspector]
    public Sprite sprite;

    void Awake()
    {
        gameObject.layer = LayerMask.NameToLayer("Interactable");
        ItemName = this.name;
        Collider = GetComponent<Collider2D>();
        sprite = gameObject.GetComponent<SpriteRenderer>().sprite;
    }
/*
    此处接口移到自己的交互脚本，这里只是提供数据的类
    public void Interact(PlayerInteractor player)
    {
        BackPackUI.Instance.SetItem(this.gameObject);
        GameObject.Destroy(this.gameObject);
    }
*/
}
