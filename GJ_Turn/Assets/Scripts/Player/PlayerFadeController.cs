using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerFadeController : MonoBehaviour
{
    public int fadeNum = 0;
    private float fadeProgress = 0f;
    private SpriteRenderer sr;
    private CapsuleCollider2D cc;
    private PlayerController pc;
    private PlayerInteractor pi;
    private XuHuaZhiUI ui;
    [SerializeField] private SettingBGM tinnitusPlayer;
    [SerializeField] private AudioSource tinnitusSource;
    [SerializeField] private AudioClip tinnitusClip;
    private readonly List<FadeController> fadeControllers = new List<FadeController>();
    private bool isFirstLoadScene = true;

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        cc = GetComponent<CapsuleCollider2D>();
        pc = GetComponent<PlayerController>();
        pi = GetComponentInChildren<PlayerInteractor>();
        ui = HUDManager.Instance.GetComponentInChildren<XuHuaZhiUI>();
    }

    private void Update()
    {
        for (int i = fadeControllers.Count - 1; i >= 0; i--)
        {
            FadeController fc = fadeControllers[i];
            if (fc == null)
            {
                fadeControllers.RemoveAt(i);
                continue;
            }
            if (fc.tag == "SpecialFadeObject" && fc.progress < 1f)
            {
                ChangeFadeProgress(Time.deltaTime / 4f);
            }
        }
        ScreenEffectManager.Instance.SetEdgeWidth(fadeNum < 45 ? fadeProgress * 0.15f / 2.5f : (fadeNum <= 50 ? Mathf.Lerp(0.45f * 0.15f / 2.5f, 0.5f * 0.15f, (fadeProgress - 0.45f) / 0.05f) : fadeProgress * 0.15f));
        ScreenEffectManager.Instance.SetEdgeIntensity(fadeNum < 45 ? fadeProgress * 0.15f / 2.5f : (fadeNum <= 50 ? Mathf.Lerp(0.45f * 0.15f / 2.5f, 0.5f * 0.15f, (fadeProgress - 0.45f) / 0.05f) : fadeProgress * 0.15f));
        ui.XHZ_Image.fillAmount = fadeProgress;
        tinnitusSource.volume = fadeNum < 45 ? fadeProgress / 2.5f / 2f : (fadeNum <= 50 ? Mathf.Lerp(0.45f / 2.5f, 0.5f, (fadeProgress - 0.45f) / 0.05f) / 2f : fadeProgress / 2f);
    }

    private void LateUpdate()
    {
        fadeNum = Mathf.FloorToInt(Mathf.Lerp(0, 100, fadeProgress));
        if (fadeNum <= 50)
        {
            sr.sortingOrder = 5;
            sr.color = new Color32(255, 255, 255, 255);
            cc.isTrigger = false;
            pi.canInteract = true;
        }
        else if (fadeNum < 100)
        {
            sr.sortingOrder = 6;
            sr.color = new Color32(255, 255, 255, 128);
            cc.isTrigger = true;
            pi.canInteract = false;
        }
        else
        {
            if (!pc.isDead)
            {
                tinnitusSource.Stop();
                pc.PlayerDie();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        FadeController fc = collider.GetComponent<FadeController>();
        if (fc != null)
        {
            fadeControllers.Add(fc);
        }
    }

    private void OnTriggerExit2D(Collider2D collider)
    {
        FadeController fc = collider.GetComponent<FadeController>();
        if (fc != null)
        {
            fadeControllers.Remove(fc);
        }
    }

    public void ChangeFadeProgress(float val)
    {
        fadeProgress = Mathf.Clamp(fadeProgress + val, 0f, 1f);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += ResetPlayerAfterScene;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= ResetPlayerAfterScene;
    }

    public void SetFadeNum(int val)
    {
        fadeProgress = val / 100f;
    }

    public void ResetPlayer()
    {
        if (SceneManager.GetActiveScene().name == "Turn(1)")
        {
            SetFadeNum(0);
        }
        else if (SceneManager.GetActiveScene().name == "Turn(2)")
        {
            SetFadeNum(51);
        }
        else if (SceneManager.GetActiveScene().name == "Turn(3)")
        {
            SetFadeNum(75);
        }
        else
        {
            SetFadeNum(0);
        }
    }

    public void ResetPlayerAfterScene(Scene scene, LoadSceneMode mode)
    {
        ResetPlayer();
        if (PlayerController.Instance.isDead)
        {
            BackPackUI.Instance.ClearBackPack();
            BackPackUI.Instance.ResetBackPackItem();
            PlayTinnitus();
        }
        else
        {
            BackPackUI.Instance.CloneItem();
        }
        if (isFirstLoadScene)
        {
            isFirstLoadScene = false;
            return;
        }
    }

    public void PlayTinnitus()
    {
        tinnitusPlayer.PlaySound(tinnitusClip);
    }
}