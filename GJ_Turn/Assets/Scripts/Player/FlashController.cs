using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class FlashController : MonoBehaviour
{
    public bool isFlashPicked = false;
    private bool isFlashPickedOri = false;
    public bool isFlashOn = false;
    public int batteryCnt = 0;
    private int batteryCntOri;
    private float dazzleTimer = 0f;
    public UnityEvent onDazzle;
    private float flashAngle = 180f;
    private float currentFlashAngle = 180f;
    private float flashAngleVelocity;
    [SerializeField] private Light2D flash;
    [SerializeField] private Light2D spotlight;
    private readonly List<GameObject> fadeTargets = new List<GameObject>();
    private LayerMask obstacleMask;
    private int interactableMask;
    [SerializeField] private AudioClip flashBurstClip;
    [SerializeField] private AudioClip flashOnClip;
    [SerializeField] private AudioClip flashOffClip;

    private void Awake()
    {
        obstacleMask = LayerMask.GetMask("Flash Obstacle");
        interactableMask = LayerMask.NameToLayer("Interactable");
    }

    private void Start()
    {
        foreach (GameObject target in fadeTargets)
        {
            Collider2D col = target.GetComponent<Collider2D>();
            if (!col)
                Debug.LogWarning($"{name} 没有碰撞箱", target);
            else
                col.enabled = false;
        }
        EnergyUI.Instance.ChangeEnergy(batteryCnt);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            bool tmp = false;
            foreach (GameObject obj in BackPackUI.Instance.backPackItems)
            {
                if (obj.name == "Flashlight")
                {
                    tmp = true;
                    break;
                }
            }
            isFlashPicked = tmp;
            if (isFlashPicked)
            {
                if (isFlashOn)
                {
                    AudioSourcePool.Instance.PlaySound(flashOffClip, AudioSourcePool.SfxId.FlashOff);
                    isFlashOn = false;
                }
                else
                {
                    AudioSourcePool.Instance.PlaySound(flashOnClip, AudioSourcePool.SfxId.FlashOn);
                    isFlashOn = true;
                }
            }
            else
            {
                isFlashOn = false;
            }
        }
        if (!isFlashPicked && isFlashOn)
        {
            isFlashOn = false;
        }
        flash.enabled = isFlashOn;
        spotlight.pointLightInnerAngle = isFlashOn ? 330f : 360f;
        if (PlayerController.Instance.moveInput != Vector2.zero)
        {
            flashAngle = Mathf.Atan2(PlayerController.Instance.moveInput.y, PlayerController.Instance.moveInput.x) * Mathf.Rad2Deg - 90f;
        }
        currentFlashAngle = Mathf.SmoothDampAngle(currentFlashAngle, flashAngle, ref flashAngleVelocity, 0.08f);
        flash.transform.rotation = Quaternion.Euler(0f, 0f, currentFlashAngle);
        spotlight.transform.rotation = Quaternion.Euler(0f, 0f, currentFlashAngle + 180f);
        dazzleTimer = Mathf.Clamp(dazzleTimer - Time.deltaTime, 0f, 0.4f);
        if (isFlashOn && batteryCnt > 0 && dazzleTimer == 0f && Input.GetKeyDown(KeyCode.Q))
        {
            AudioSourcePool.Instance.PlaySound(flashBurstClip, AudioSourcePool.SfxId.FlashBurst);
            ScreenEffectManager.Instance.ScreenFlash(0.3f, 0.02f, 0.38f);
            StartCoroutine(Dazzle());
            batteryCnt--;
            dazzleTimer = 0.4f;
            EnergyUI.Instance.ChangeEnergy(batteryCnt);
        }
        List<GameObject> embodieds = new List<GameObject>();
        foreach (GameObject target in fadeTargets)
        {
            FadeController fc = target.GetComponent<FadeController>();
            if (IsInFlash(target.transform.position) && isFlashOn)
            {
                if (fc.fadeType != FadeController.FadeType.CantDefade)
                {
                    fc.Rampto(1f);
                }
            }
            else if (fc.progress != 1f) fc.Rampto(0f);//实现松手回退进度
            if (fc.progress == 1f)
            {
                Collider2D col = fc.GetComponent<Collider2D>();
                if (col != null)
                    col.enabled = true;
                target.layer = interactableMask;
                embodieds.Add(target);
            }
        }
        foreach (GameObject e in embodieds)//从列表中移除已实体化物品
        {
            DelTarget(e);
        }
    }

    private bool IsInFlash(Vector2 targetPos)
    {
        Vector2 origin = transform.position;
        Vector2 toTarget = targetPos - origin;
        float dist = toTarget.magnitude;
        if (dist > 8f)
        {
            return false;
        }
        float targetAngle = Mathf.Atan2(toTarget.y, toTarget.x) * Mathf.Rad2Deg - 90f;
        if (Mathf.Abs(Mathf.DeltaAngle(currentFlashAngle, targetAngle)) > 27.5f)
        {
            return false;
        }
        RaycastHit2D hit = Physics2D.Raycast(origin, toTarget.normalized, dist, obstacleMask);
        return hit.collider == null;
    }

    public float GetCurrentFlashAngle()
    {
        return currentFlashAngle;
    }

    public void AddTarget(GameObject gameObject)
    {
        if (!fadeTargets.Contains(gameObject))
        {
            fadeTargets.Add(gameObject);
        }
    }

    public void DelTarget(GameObject gameObject)
    {
        fadeTargets.Remove(gameObject);
    }

    IEnumerator Dazzle()
    {
        onDazzle?.Invoke();
        float timer = 0f;
        while (timer <= 0.02f)
        {
            flash.volumeIntensity = 3.5f * (1f - (0.02f - timer) / 0.02f * (0.02f - timer) / 0.02f * (0.02f - timer) / 0.02f);
            timer += Time.deltaTime;
            yield return null;
        }
        while (timer <= 0.4f)
        {
            flash.volumeIntensity = 3.5f * (1f - (timer - 0.02f) / 0.38f * (timer - 0.02f) / 0.38f);
            timer += Time.deltaTime;
            yield return null;
        }
        flash.volumeIntensity = 0f;
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += ResetFlashAfterScene;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= ResetFlashAfterScene;
    }

    public void ResetFlash()
    {
        isFlashPicked = isFlashPickedOri;
        isFlashOn = false;
        batteryCnt = batteryCntOri;
        EnergyUI.Instance.ChangeEnergy(batteryCnt);
        dazzleTimer = 0f;
        flashAngle = 180f;
        currentFlashAngle = 180f;
    }

    public void ResetFlashAfterScene(Scene scene, LoadSceneMode mode)
    {
        if (!PlayerController.Instance.isDead)
        {
            isFlashPickedOri = isFlashPicked;
            batteryCntOri = batteryCnt;
        }
    }
}