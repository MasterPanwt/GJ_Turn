using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{

    public GameObject pausePanel; //暂停界面

    public GameObject audioSetting; //音量设置

    public string firstTurnSceneName;

    public string mainMune; //回到主菜单

    private bool isPause;

    public static PauseMenu Instance {get ;private set;}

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
        isPause = false;
        
    }

    void Update()  //判断是否停止
    {
        if (Input.GetKeyDown(KeyCode.Escape))  //其他界面是退出对应界面
        {
            
            if(BackPackManager.Instance.backPackPanel.activeInHierarchy)
            {
                BackPackManager.Instance.CloseBackPack();
            }
            else if(DecodePanelManager.Instance.DecodePanel.activeInHierarchy)
            {
                DecodePanelManager.Instance.CloseDecodePanel();
            }
            else if(CollectManager.Instance.introPanel.activeInHierarchy)
            {
                CollectManager.Instance.OpenIntroPanel();
            }
            else 
            {
                if(!isPause)
                {
                    PauseGame();
                    isPause = true;
                }
                
            }
            
        }
    }

    public void PauseGame() //暂停
    {
        pausePanel.SetActive(true); //激活暂停面板

        Time.timeScale = 0f; //改变时间流逝
    }

    public void ResumeGame() //继续游戏
    {
        pausePanel.SetActive(false);
        isPause = false;
        Time.timeScale = 1f;
    }

    public void RestartGame()  //重开
    {
        // 先恢复游戏时间 
        Time.timeScale = 1f; 
        isPause = false;

        // 销毁所有 DontDestroyOnLoad 对象
        DestroyAllPersistentObjects();


        //加载场景名
        SceneManager.LoadScene(firstTurnSceneName);

        pausePanel.SetActive(false);
    } 
    
    public void Quit()  //退出游戏
    {
        Application.Quit();
    }

    public void OpenAudioSettings() //打开音量设置
    {
        CloseAllPanel();
        audioSetting.SetActive(true); //将这个物体激活
    }
    public void BackPauseMenu() //回到暂停
    {
        CloseAllPanel();
        pausePanel.SetActive(true);
    }

    private void CloseAllPanel () //关闭所有面板
    {
        pausePanel.SetActive(false);
        audioSetting.SetActive(false);
    }

    public void ReloadGame()  //回到主菜单
    {
        isPause = false;
        Time.timeScale = 1f;
        // 销毁所有 DontDestroyOnLoad 对象
        DestroyAllPersistentObjects();
        SceneManager.LoadScene(mainMune);
        CloseAllPanel ();
    }
    //回到主菜单时删除所有数据
    private static void DestroyAllPersistentObjects()
    {
        // 创建一个临时物体，把它设为 DontDestroyOnLoad 场景的根，
        // 然后遍历它下面的所有子物体销毁
        var temp = new GameObject("TempPersistentRoot");
        DontDestroyOnLoad(temp);

        var persistentScene = temp.scene;
        var roots = persistentScene.GetRootGameObjects();

        foreach (var go in roots)
        {
            if (go != temp) // 别把临时物体自己删了
                Object.Destroy(go);
        }

        Object.Destroy(temp);
    }
}
