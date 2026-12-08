using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class CollectManager : MonoBehaviour
{
    public static CollectManager Instance {get ;private set;}

    private int n = 0 ; //轮回数

    public GameObject collectionsCount ; 

    //public GameObject collectionsCount ; 
    public GameObject collections ; 
    public TMP_Text collectionIntroText;
    public TMP_Text turns_text;
    public GameObject player;

    public GameObject introPanel;
    private bool isOpen = false;
    [SerializeField] public Sprite[] _collectionImage;
    [SerializeField] public Sprite[] _collectionCountImage;
    [SerializeField] public string[] _collectionIntro;
    [SerializeField] public string[] _turns_text;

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
        NextImage();
        introPanel.SetActive(false);
        player = GameObject.FindGameObjectWithTag("Player");

    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.R))
        {
            OpenIntroPanel();
            
        }
    }

    public void NextImage()
    {
        
        collections.GetComponent<Image>().sprite = _collectionImage[n];
        collectionsCount.GetComponent<Image>().sprite = _collectionCountImage[n];
        collectionIntroText.text = _collectionIntro[n];
        turns_text.text = _turns_text[n];
        n ++ ;//切换到下一个图片
    }

    public void OpenIntroPanel()
    {
        if(!isOpen)
        {
            introPanel.SetActive(true);
            if(player != null)player.GetComponent<PlayerController>().canMove = false;

            Time.timeScale = 0f;
        }
        else
        {
            introPanel.SetActive(false);
            if(player != null)player.GetComponent<PlayerController>().canMove = true;

            Time.timeScale = 1f;

        }
        isOpen = !isOpen;
    }
}
