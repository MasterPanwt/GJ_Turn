using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using TMPro;
using Unity.VisualScripting;
public class SubmitBotton : MonoBehaviour
{
    public static SubmitBotton Instance {get ;private set;}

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
        SubmitPanel.SetActive(false);

    }
    public GameObject SubmitPanel ;  //提交确认界面

    public Action onConfirm; //待确认的事件

    public string submitObjectName;

    public string checkName ;

    public TMP_Text errorOBJ_Text;

    public bool isSubmitOBJs = false; //是否要上交多个物品


    public ItemInBackPack SubmitOBJ;

    public void OpenSubmitPanal()  //打开确认页面
    {
        SubmitPanel.SetActive(true);
    }

        
    //5.1 是 执行判断语句
    public void OnConfirm()
    {
        SubmitPanel.SetActive(false);
        
        if(CheckSubmit())
        {
            onConfirm.Invoke();
            if(!isSubmitOBJs)
            {

                BackPackManager.Instance.CloseBackPack();
            }
            SubmitOBJ.OutBackPack();

            
        }
        else
        {
            StartCoroutine(CheckError()); //提交错误提示
            SubmitPanel.SetActive(false);
        }
        
    }

    //5.2 否 返回背包界面重新选择 

    public void OnCancel()
    {
        SubmitPanel.SetActive(false);
    }

    public bool CheckSubmit()
    {
        Debug.Log("检查" + checkName + "和" + submitObjectName + "是否匹配");
        if(checkName == submitObjectName)
        {
            Debug.Log("这两个物体相同");
        }
        
        return checkName == submitObjectName;
    }

    private IEnumerator CheckError()
    {
        errorOBJ_Text.text = "这个好像没什么作用";
        yield return new WaitForSecondsRealtime(1); //等待一秒
        errorOBJ_Text.text = null;
    }


}
