using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.Events;
/*
***交互带密码的文件夹时的特殊系统***
1. 面板为半透明深色方框，进入面板时冻结角色操控。
2. 四位密码，满四个数字之后不检测数字输入，密码是0721。
3. 输入数字后实时显示数字
4. 按Backspace删除已输入数字
5. 鼠标点击面板上确认按钮结束输入并验证密码。
*/
public class DecodePanelManager : MonoBehaviour
{
    public static DecodePanelManager Instance {get ;private set;}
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
        //password = "1234" ; //测试密码
        inputPassword = "";
        DecodePanel.SetActive(false);
        CheckPanel.SetActive(false);
    }
    public GameObject DecodePanel ;
    public GameObject CheckPanel ;
    public TMP_Text showPassWord ;
    public TMP_Text errorOBJ_Text;

    public string inputPassword;
    public string password;
    public UnityAction OnConfirmFun; //待激活的函数

    //外部调用密码系统api
    public void StartDecode(string _passWord ,UnityAction _action)
    {
        OnConfirmFun = _action;
        password = _passWord; //设置正确密码
        DecodePanel.SetActive(true);
        
    }
    /*和暂停界面冲突了
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            CloseDecodePanel();
        }
    }
    */

    //检查密码是否正确
    private bool CheckPassword()
    {
        bool isTrue = true;
        for (int i = 0 ; i < 4 ; i ++)
        {
            if(password[i] != inputPassword[i])
            {
                isTrue = false;
            }
        }
        return isTrue;
    }

    //按键输入密码，挂在数字按键上
    public void OnNumberPressed(string number)
    {
        if (inputPassword.Length >= password.Length) return; //输入过度返回

        inputPassword += number; //输入数字

        showPassWord.text = inputPassword; //更新ui

        if (inputPassword.Length == password.Length)
            CheckPanel.SetActive(true); //密码达到长度弹出确认密码

    }

    //确认界面的 提交密码及激活函数
    public void OnConfirm()
    {
        if(CheckPassword()) //密码正确
        {
            inputPassword = "";//清空密码
            showPassWord.text = inputPassword;
            DecodePanel.SetActive(false);
            CheckPanel.SetActive(false);
            OnConfirmFun.Invoke(); //激活函数
        }
        else //密码错误
        {
            inputPassword = "";
            showPassWord.text = inputPassword;
            StartCoroutine(CheckError()); //提交错误提示
            CheckPanel.SetActive(false);

        }
        
    }

    //确认界面的 取消按钮 返回空密码状态 ,也是清空按钮
    public void OnCancel()
    {
        inputPassword = "";
        showPassWord.text = inputPassword;
        CheckPanel.SetActive(false);
    }

    //显示密码错误
    private IEnumerator CheckError()
    {
        errorOBJ_Text.text = "密码错误";
        yield return new WaitForSecondsRealtime(1); //等待一秒
        errorOBJ_Text.text = null;
    }

    public void CloseDecodePanel()
    {
        DecodePanel.SetActive(false);
        inputPassword = "";
        showPassWord.text = inputPassword;
        CheckPanel.SetActive(false);
    }


}
