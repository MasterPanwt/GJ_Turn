using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerChecker : MonoBehaviour
{
    public DoorInteractable doorInteractable;

    public DoorEnemyController doorEnemy;
    public PlayerInteractor player;
    void Awake()
    {
        doorInteractable = GetComponentInParent<DoorInteractable>();
        doorEnemy = GetComponentInChildren<DoorEnemyController>();
        player = FindFirstObjectByType<PlayerInteractor>();
    }
    void Start()
    {
        doorEnemy.gameObject.SetActive(false);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        ScreenEffectManager.Instance.ScreenShake(0.05f, 0.02f, 0.1f);
        if (doorInteractable.isClosed) { doorInteractable.Interact(player); }
        doorInteractable.Interact(player);
        doorEnemy.gameObject.SetActive(true);
        doorEnemy.transform.SetParent(doorInteractable.transform);
        Destroy(this);
    }
}
