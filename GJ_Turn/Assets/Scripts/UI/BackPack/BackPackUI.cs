using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;


public class BackPackUI : MonoBehaviour
{
    public static BackPackUI Instance {get ;private set;}

    public GameObject[] backPackItems = new GameObject[6]; //六个空格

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
        CloneItem(); //开局先克隆一下
    }
    void Start()
    {
        SwapItem();
        
    }
/* 测试克隆的按键
    void Update()
    {
        
        if(Input.GetKeyDown(KeyCode.C))
        {
            CloneItem(); //克隆
        }
        
        if(Input.GetKeyDown(KeyCode.R))
        {
            ResetBackPackItem() ; //填入数据
        }
        if(Input.GetKeyDown(KeyCode.L))
        {
            ClearBackPack(); //清空背包
        }
    }
*/


    //遍历位置然后找到空位(测试成功)
    private GameObject GetIcon()
    {
        foreach (GameObject backPackIcon in backPackItems)
        {
            if (backPackIcon.GetComponent<Image>().sprite == null)
            {
                return backPackIcon;
            }
        }
        Debug.Log("背包已满");
        return backPackItems[0];
    }
    //将物品信息填入空位，结合交互函数实现(测试成功)
    //填入有物品名，介绍，图片,默认是背包里物品是一次性的
    public void SetItem(GameObject gameObjectItem , bool _canDestory = true) //将前者（空格）中填入后者的数据
    {
        Item item = gameObjectItem.GetComponent<Item>();
        GameObject back = GetIcon(); //获取空格
        ItemInBackPack myBackPackItem = back.GetComponent<ItemInBackPack>(); //获取空格上的空格脚本
        //编辑空格脚本数据
        myBackPackItem.sprite = item.sprite; 
        myBackPackItem.data = item.Data;
        myBackPackItem.name = item.name;
        myBackPackItem.canDestory = _canDestory;
        //将空格的图片换成物品的
        back.GetComponent<Image>().sprite = item.sprite;
        //删除该物品
        Destroy(gameObjectItem);
    }

    //重新排序
    public void SwapItem()
    {
        for (int i = 0 ; i < 5 ; i ++)
        {
            if (backPackItems[i].GetComponent<Image>().sprite == null && backPackItems[i+1].GetComponent<Image>().sprite != null )
            {
                Debug.Log("交换");
                Vector3 temp = backPackItems[i].transform.position;
                backPackItems[i].transform.position = backPackItems[i + 1].transform.position ;
                backPackItems[i + 1 ].transform.position = temp ;
                GameObject tempObj = backPackItems[i];
                backPackItems[i] = backPackItems[i + 1];
                backPackItems[i + 1] = tempObj; 
            }
        }
    }

    public GameObject[] backPackItemsClone = new GameObject[6]; //克隆6个新空位

    public void CloneItem()
    {
        if(backPackItemsClone != null)//删除上次克隆物品
        {
            foreach (GameObject temp in backPackItemsClone)
            {
                Destroy(temp);
            }
        }
        for(int i = 0 ; i < 6 ; i++) //开始克隆
        {
            backPackItemsClone[i] = GameObject.Instantiate(backPackItems[i], backPackItems[i].transform.parent);
            backPackItemsClone[i].name = backPackItems[i].name ; //将名字统一
        }
        foreach (GameObject temp in backPackItemsClone)
        {
            temp.SetActive(false);
        }
    }

    public void ResetBackPackItem()
    {
        for(int i = 0 ; i < 6 ; i++)
        {
            if(backPackItemsClone[i].name != "GameObjectImage(Clone)")
            {
                //这个和普通物品不一样放入
                ItemInBackPack item = backPackItemsClone[i].GetComponent<ItemInBackPack>();
                GameObject back = GetIcon(); //获取空格
                ItemInBackPack myBackPackItem = back.GetComponent<ItemInBackPack>(); //获取空格上的空格脚本
                //编辑空格脚本数据
                myBackPackItem.sprite = item.sprite; 
                myBackPackItem.data = item.data;
                myBackPackItem.name = item.name;
                myBackPackItem.canDestory = item.canDestory;
                //是否摧毁保持默认，可能有 bug（已修
                //myBackPackItem.canDestory = _canDestory;
                //将空格的图片换成物品的
                back.GetComponent<Image>().sprite = item.sprite;
            }
        }
    }
    public void ClearBackPack()
    {
        for(int i = 5 ; i >= 0 ; i --) //得从后向前清除不然会出bug
        {
            GameObject backPackIcon =  backPackItems[i];
            backPackIcon.GetComponent<ItemInBackPack>().canDestory = true;
            backPackIcon.GetComponent<ItemInBackPack>().OutBackPack();
        }
    }
}
