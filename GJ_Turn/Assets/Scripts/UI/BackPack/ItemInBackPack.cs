using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class ItemInBackPack : MonoBehaviour
{
    [HideInInspector]
    public string itemName ;

    [Header("介绍")]
    [TextArea(3,4)] 
    public string data ;

    [HideInInspector]
    public Sprite sprite;

    public GameObject introPanel ;

    public GameObject submitBotton;

    public bool canDestory = true;




    void Awake()
    {
        itemName = this.name;
        
        sprite = gameObject.GetComponent<Image>().sprite;
    }

    //提交物品执行流程

    //1. 遇到需要提交物品的交互
    //2. 点击交互 在交互脚本内

    //3. 交互显示背包界面，弹出提交页面 在交互函数里写+

    //4.点击提交 在提交按钮脚本

    //5.是否确认提交 在提交按钮

    //5.1 是 执行判断语句

    //5.2 否 返回背包界面重新选择 

    //6 判断是否正确  传入对应名字
    public void setSubmitObject()    
    {
        SubmitBotton.Instance.submitObjectName = this.name;
        SubmitBotton.Instance.SubmitOBJ = this;
    }
    //6.1 是 执行交互  根据返回类型执行

    //6.2 否 弹出“好像没什么作用”的弹窗

    //点击弹出介绍面板
    public void OpenIntroPanal()
    {
        if(BackPackManager.Instance.isSubmitting)//判断是不是需要用的时候打开
        {
            SubmitBotton.Instance.submitObjectName = this.name;
            submitBotton.SetActive(true);//是： 弹出是否确实使用
        }
        else
        {
            submitBotton.SetActive(false);
        }
        if(sprite != null)//如果点击空就不起作用
        {
            introPanel.SetActive(true);
            TMP_Text IntroText = introPanel.GetComponentInChildren<TMP_Text>();
            IntroText.text = this.GetComponentInChildren<ItemInBackPack>().data;
        }
        else
        {
            Debug.Log("这个格子是空");
        }
        setSubmitObject(); //设置了交互的物体


        //如果这个物品是电池Battery

        if(this.name == "Battery" )
        {
            SubmitBotton.Instance.submitObjectName = this.name;
            submitBotton.SetActive(true);//是： 弹出是否确实使用
            BackPackManager.Instance.SubmitItem("Battery", SumbmitAction , false); //使用电池，且不关闭介绍界面
        }
    }

    public void OutBackPack()
    {
        if(canDestory)
        {
            itemName = "GameObjectImage"; //将其名字设置为默认
            name = itemName;
        
            gameObject.GetComponent<Image>().sprite = null; //移除图片
            sprite = null;

            BackPackUI.Instance.SwapItem();
        }
        
    }
    public void SumbmitAction()
    {
        PlayerController.Instance.GetComponentInChildren<FlashController>().batteryCnt = 3;
        EnergyUI.Instance.ChangeEnergy(3);
    }

}
