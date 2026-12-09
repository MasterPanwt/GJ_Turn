using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;

public class UIaudioSource : MonoBehaviour
{
    [SerializeField] private AudioClip uiClickChip;
    private PointerEventData pointerEventData;
    private List<RaycastResult> raycastResults = new List<RaycastResult>();

    void Update()
    {
        // 检测鼠标左键按下 (在手机上也会自动映射为单指触摸)
        if (Input.GetMouseButtonDown(0))
        {
            DetectAndPlaySound();
        }
    }

    private void DetectAndPlaySound()
    {
        if (EventSystem.current == null) return;

        // 1. 初始化射线数据
        if (pointerEventData == null)
        {
            pointerEventData = new PointerEventData(EventSystem.current);
        }
        pointerEventData.position = Input.mousePosition;

        // 2. 发射UI射线获取点击到的物体
        raycastResults.Clear();
        EventSystem.current.RaycastAll(pointerEventData, raycastResults);

        // 3. 遍历检测到的UI
        foreach (var result in raycastResults)
        {
            // 获取物体上的 Button 组件（包括父物体上的）
            Button btn = result.gameObject.GetComponentInParent<Button>();
            
            // 如果点中了按钮，并且按钮是可交互状态（未禁用）
            if (btn != null && btn.interactable)
            {
                // 调用你的单例音频管理器发声
                if (AudioSourcePool.Instance != null)
                {
                    AudioSourcePool.Instance.PlaySound(uiClickChip , AudioSourcePool.SfxId.UiClick);
                }
                
                // 既然已经找到了最上层的按钮，直接跳出循环，避免一次点击播放多次
                break; 
            }
        }
    }
}

