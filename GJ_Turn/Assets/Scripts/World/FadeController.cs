using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;

public class FadeController : MonoBehaviour
{
    public enum FadeType
    {
        Normal, CantDefade, TriggerAfterDefade
    }

    public static GameObject player { get; private set; }
    public static PlayerController playerController { get; private set; }
    public static FlashController flashController { get; private set; }

    public FadeType fadeType;
    SpriteRenderer sr;
    [SerializeField] private float fullduration = 1.2f;
    [Range(0f,1f)] public float progress = 0f;
    private float lastProgress = 0f;
    private AudioSource fadeSource;

    Coroutine _co;
    Collider2D _collider;

    private void Awake()
    {
        _collider = GetComponent<Collider2D>();
        if (_collider == null)
        {
            Debug.LogError($"[{name}] 没有 Collider2D", this);
            this.enabled = false;
        }
        _collider.enabled = true;
        _collider.isTrigger = true;
        sr = GetComponent<SpriteRenderer>();
        if(sr == null)
        {
            Debug.LogError($"[{name}] 没有 SpriteRenderer", this);
            this.enabled = false; 
        }
        if (fadeType != FadeType.CantDefade)
        {
            fadeSource = GetComponent<AudioSource>();
        }
    }

    private void Start()
    {
        if (fadeType != FadeType.CantDefade)
        {
            if (fadeSource.isPlaying)
            {
                fadeSource.Stop();
            }
        }
        playerController = PlayerController.Instance;
        player = playerController.gameObject;
        flashController = playerController.GetComponentInChildren<FlashController>();
        flashController.AddTarget(this.gameObject);
        Apply(progress);
    }

    private void Update()
    {
        if (fadeType != FadeType.CantDefade)
        {
            if (progress == 1f && fadeSource.isPlaying)
            {
                fadeSource.Stop();
            }
            if (progress > lastProgress && !fadeSource.isPlaying)
            {
                if (progress == 1f)
                {
                    fadeSource.Stop();
                }
                else
                {
                    fadeSource.time = (fadeSource.clip.length - fullduration) + fullduration * progress;
                    fadeSource.Play();
                }
            }
            else if (progress < lastProgress && fadeSource.isPlaying)
            {
                fadeSource.Stop();
            }
            lastProgress = progress;
        }
    }

    private void OnDestroy()
    {
        if (flashController != null)
        {
            flashController.DelTarget(this.gameObject);
        }
    }
    public void Rampto(float to)
    {
        if (_co != null) StopCoroutine(_co);
        _co = StartCoroutine(Run(to));

    }

    IEnumerator Run(float to)//通过携程实现按时间改变不透明度
    {
        float from = progress;
        float travel = Mathf.Abs( progress - to);
        if (travel < 0.0001f)
        {
            Apply(progress);
            yield break;
        }
            
        float elapsed = 0f;//已经过去的时间
        float need = travel * fullduration;//需要的时间

        while (elapsed < need)
        {
            elapsed += Time.deltaTime;
            progress = Mathf.Lerp(from, to, elapsed / need);//按时间改变不透明度
            Apply(progress);
            yield return null;
        }
        progress = to;
        Apply(to);
    }
    public void Apply(float val)//改变不透明度
    {
        if (val == 1f && fadeType != FadeType.TriggerAfterDefade)
        {
            _collider.isTrigger = false;
        }
        else
        {
            _collider.isTrigger = true;
        }
        float a = Mathf.Lerp(128f / 255f, 1f, Mathf.Clamp01(val));
        Color c = sr.color;
        c.a = a;
        sr.color = c;
    }
}