using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HUDManager : MonoBehaviour
{
    // Start is called before the first frame update
    public static HUDManager Instance {get ;private set;}

    private Canvas _canvas;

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
        _canvas = this.gameObject.GetComponent<Canvas>();

        
    }

    void Update()
    {
        if(_canvas.worldCamera == null)
        {
            _canvas.worldCamera = Camera.main;
        }
    }
}
