using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class ScreenEffectManager : MonoBehaviour
{
    public static ScreenEffectManager Instance { get; private set; }
    [SerializeField] private FullScreenPassRendererFeature fullscreenFeatureEffect;
    [SerializeField] private FullScreenPassRendererFeature fullscreenFeaturePosition;
    private Material matEffect;
    private Material matPosition;
    private static readonly int colorID = Shader.PropertyToID("_Color");
    private static readonly int fadeID = Shader.PropertyToID("_Fade");
    private static readonly int edgeWidthID = Shader.PropertyToID("_EdgeWidth");
    private static readonly int edgeIntensityID = Shader.PropertyToID("_EdgeIntensity");
    private static readonly int edgeColorID = Shader.PropertyToID("_EdgeColor");
    private static readonly int shakeOffsetID = Shader.PropertyToID("_ShakeOffset");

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

    private IEnumerator FadeTransRoutine(float to, float duration)
    {
        float start = matEffect.GetFloat(fadeID), timer = 0f;
        while (timer <= duration)
        {
            SetFade(Mathf.Lerp(start, to, timer / duration));
            timer += Time.deltaTime;
            yield return null;
        }
        SetFade(to);
    }

    private IEnumerator ScreenFlashRoutine(float inTime, float outTime)
    {
        SetColor(Color.white);
        yield return FadeTransRoutine(1f, inTime);
        yield return FadeTransRoutine(0f, outTime);
    }

    private IEnumerator ScreenShakeRoutine(float intensity, float interval, float duration)
    {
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

    public void ScreenFadeTrans(Color col, float to, float duration)
    {
        SetColor(col);
        StartCoroutine(FadeTransRoutine(to, duration));
    }

    public void ScreenFlash(float inTime, float outTime)
    {
        StartCoroutine(ScreenFlashRoutine(inTime, outTime));
    }

    public void ScreenShake(float intensity, float interval, float duration)
    {
        StartCoroutine(ScreenShakeRoutine(intensity, interval, duration));
    }
}