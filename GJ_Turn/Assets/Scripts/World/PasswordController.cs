using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PasswordController : MonoBehaviour
{
    private PlayerFadeController pfc;
    private SpriteRenderer sr;

    void Start()
    {
        pfc = PlayerController.Instance.GetComponent<PlayerFadeController>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        sr.color = new Color(1f, 1f, 1f, pfc.fadeNum <= 50 ? 0 : Mathf.Lerp(0f, 0.5f, (pfc.fadeNum - 50f) / 50f));
    }
}