using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class ScreenEffectManager : MonoBehaviour
{
    public static ScreenEffectManager Instance { get; private set; }
    [SerializeField] private FullScreenPassRendererFeature fullscreenFeatureEffect;
    [SerializeField] private FullScreenPassRendererFeature fullscreenFeaturePosition;
    [SerializeField] private TextMeshProUGUI text;
    private Material matEffect;
    private Material matPosition;
    private static readonly int colorID = Shader.PropertyToID("_Color");
    private static readonly int fadeID = Shader.PropertyToID("_Fade");
    private static readonly int edgeWidthID = Shader.PropertyToID("_EdgeWidth");
    private static readonly int edgeIntensityID = Shader.PropertyToID("_EdgeIntensity");
    private static readonly int edgeColorID = Shader.PropertyToID("_EdgeColor");
    private static readonly int shakeOffsetID = Shader.PropertyToID("_ShakeOffset");

    private PlayerInteractor pi;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        matEffect = fullscreenFeatureEffect.passMaterial;
        matPosition = fullscreenFeaturePosition.passMaterial;
    }

    private void Start()
    {
        SetColor(Color.black);
        SetFade(0f);
        SetEdgeWidth(0f);
        SetEdgeIntensity(0.12f);
        SetEdgeColor(Color.white);
        SetShakeOffset(new Vector2(0f, 0f));
        SetText("AnoSaki");
        SetTextAlpha(0f);
    }

    private void Update()
    {
        if (pi == null && PlayerController.Instance != null)
        {
            pi = PlayerController.Instance.GetComponentInChildren<PlayerInteractor>();
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void SetColor(Color val)
    {
        matEffect.SetColor(colorID, val);
    }

    public void SetFade(float val)
    {
        matEffect.SetFloat(fadeID, val);
    }

    public void SetEdgeWidth(float val)
    {
        matEffect.SetFloat(edgeWidthID, val);
    }

    public void SetEdgeIntensity(float val)
    {
        matEffect.SetFloat(edgeIntensityID, val);
    }

    public void SetEdgeColor(Color val)
    {
        matEffect.SetColor(edgeColorID, val);
    }

    public void SetShakeOffset(Vector2 val)
    {
        matPosition.SetVector(shakeOffsetID, val);
    }

    public void SetText(string val)
    {
        text.text = val;
    }

    public void SetTextAlpha(float val)
    {
        text.color = new Color(1f, 1f, 1f, val);
    }

    private IEnumerator FadeTransRoutine(float to, float duration)
    {
        if (duration <= 0f)
        {
            SetFade(to);
            yield break;
        }
        float start = matEffect.GetFloat(fadeID), timer = 0f;
        while (timer <= duration)
        {
            SetFade(Mathf.Lerp(start, to, timer / duration));
            timer += Time.deltaTime;
            yield return null;
        }
        SetFade(to);
    }

    private IEnumerator ScreenFlashRoutine(float val, float inTime, float outTime)
    {
        SetColor(Color.white);
        if (inTime <= 0f)
        {
            SetFade(val);
        }
        else
        {
            yield return FadeTransRoutine(val, inTime);
        }
        if (outTime <= 0f)
        {
            SetFade(0f);
            yield break;
        }
        yield return FadeTransRoutine(0f, outTime);
    }

    private IEnumerator ScreenShakeRoutine(float intensity, float interval, float duration)
    {
        if (duration <= 0f)
        {
            yield break;
        }
        float timer = 0f, intervalTimer = 0f;
        while (timer <= duration)
        {
            SetShakeOffset(new Vector2(UnityEngine.Random.Range(-Mathf.Lerp(0, intensity, 1f - timer / duration), Mathf.Lerp(0, intensity, 1f - timer / duration)), UnityEngine.Random.Range(-Mathf.Lerp(0, intensity, 1f - timer / duration), Mathf.Lerp(0, intensity, 1f - timer / duration))));
            intervalTimer = 0f;
            while (intervalTimer <= interval)
            {
                intervalTimer += Time.deltaTime;
                timer += Time.deltaTime;
                yield return null;
            }
        }
        SetShakeOffset(new Vector2(0f, 0f));
    }

    private IEnumerator TextAlphaTransRoutine(float to, float duration)
    {
        if (duration <= 0f)
        {
            SetTextAlpha(to);
            yield break;
        }
        float start = text.color.a, timer = 0f;
        while (timer <= duration)
        {
            SetTextAlpha(Mathf.Lerp(start, to, timer / duration));
            timer += Time.deltaTime;
            yield return null;
        }
        SetTextAlpha(to);
    }

    private IEnumerator BlackscreenTextRoutine(string val, float screenInTime, float textInTime, float duration, float textOutTime, float screenOutTime)
    {
        if (pi != null)
        {
            PlayerController.Instance.canMove = false;
            pi.canInteract = false;
        }
        SetText(val);
        SetColor(Color.black);
        if (screenInTime <= 0f)
        {
            SetFade(1f);
        }
        else
        {
            yield return FadeTransRoutine(1f, screenInTime);
        }
        if (textInTime <= 0f)
        {
            SetTextAlpha(1f);
        }
        else
        {
            yield return TextAlphaTransRoutine(1f, textInTime);
        }
        if (duration > 0f)
        {
            yield return new WaitForSeconds(duration);
        }
        if (textOutTime <= 0f)
        {
            SetTextAlpha(0f);
        }
        else
        {
            yield return TextAlphaTransRoutine(0f, textOutTime);
        }
        if (screenOutTime <= 0f)
        {
            SetFade(0f);
            if (pi != null)
            {
                PlayerController.Instance.canMove = true;
                pi.canInteract = true;
            }
            yield break;
        }
        yield return FadeTransRoutine(0f, screenOutTime);
        if (pi != null)
        {
            PlayerController.Instance.canMove = true;
            pi.canInteract = true;
        }
    }

    public CoroutineWaiter ScreenFadeTrans(Color col, float to, float duration)
    {
        SetColor(col);
        return new CoroutineWaiter(FadeTransRoutine(to, duration));
    }

    public CoroutineWaiter ScreenFlash(float val, float inTime, float outTime)
    {
        return new CoroutineWaiter(ScreenFlashRoutine(val, inTime, outTime));
    }

    public CoroutineWaiter ScreenShake(float intensity, float interval, float duration)
    {
        return new CoroutineWaiter(ScreenShakeRoutine(intensity, interval, duration));
    }

    public CoroutineWaiter TextAlphaTrans(float to, float duration)
    {
        return new CoroutineWaiter(TextAlphaTransRoutine(to, duration));
    }

    public CoroutineWaiter BlackscreenText(string val, float screenInTime, float textInTime, float duration, float textOutTime, float screenOutTime)
    {
        return new CoroutineWaiter(BlackscreenTextRoutine(val, screenInTime, textInTime, duration, textOutTime, screenOutTime));
    }
}