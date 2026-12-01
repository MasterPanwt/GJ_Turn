using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackPackManager : MonoBehaviour
{
    public static BackPackManager Instance {get ;private set;}

    public GameObject backPackPanel;
    public GameObject IntroPanel;

    public bool isSubmitting ;  //可以在交互中改，作用在每个背包空格内

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        CloseBackPack();
    }

    //打开背包
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.B))
        {
            if(!backPackPanel.activeInHierarchy)
            {
                isSubmitting = false;
                Debug.Log("打开背包");
                OpenBackPack();
            }
            else
            {
                CloseBackPack();
            }
            
        }
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            CloseBackPack();
        }
    }

    //判断是否主动打开背包
    public void OpenBackPack()
    {
        IntroPanel.SetActive(false);
        backPackPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    //关闭背包
    public void CloseBackPack()
    {
        backPackPanel.SetActive(false);
        Time.timeScale = 1f;
    }
    
    //第一个参数为检查提交对象的名字，第二个是判断成功执行的函数
    public void SubmitItem(string _checkName , Action _action)
    {
        Debug.Log("要对比的物体是" + _checkName);
        isSubmitting = true; //设置为提交状态
        SubmitBotton.Instance.checkName = _checkName; //将要比较的名字写在这
        SubmitBotton.Instance.onConfirm = _action; //将提交成功后要执行的函数写在这
        OpenBackPack();  //打开背包
    }

    public void SubmitItems(string[] _checkNames , Action _action , int n )
    {
        for(int i = 0 ; i < n ; i ++)
        {
            Debug.Log("要对比的物体是" + _checkNames[i]);
            
        }
    }
}
