using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorEnemyController : MonoBehaviour
{
    public static GameObject player { get; private set; }
    public static PlayerController playerController { get; private set; }
    public static FlashController flashController { get; private set; }
    public DoorInteractable doorInteractable;

    private bool isRegistered = false;
    private void Awake()
    {
        doorInteractable = GetComponentInParent<DoorInteractable>();
        if(doorInteractable == null)
        {
            Debug.LogWarning("No DoorInteractable");
        }
    }
    private void Start()
    {
        if (player == null)
        {
            playerController = PlayerController.Instance;
            player = playerController.gameObject;
            flashController = playerController.GetComponentInChildren<FlashController>();
        }
        if (flashController != null && !isRegistered)
        {
            flashController.onDazzle.AddListener(CheckDazzle);
            isRegistered = true;
        }
    }

    private void OnEnable()
    {
        if (flashController != null)
        {
            flashController.onDazzle.AddListener(CheckDazzle);
        }

        doorInteractable.isLocked = true;
    }

    private void OnDisable()
    {
        doorInteractable.isLocked = false;
        if (flashController != null)
        {
            flashController.onDazzle.AddListener(CheckDazzle);
        }
    }

    private void CheckDazzle()
    {
        Vector2 selfPos = transform.position;
        Vector2 playerPos = player.transform.position;
        Vector2 toTarget = selfPos - playerPos;
        float dist = toTarget.magnitude;
        if (dist > 8f)
        {
            return;
        }
        float targetAngle = Mathf.Atan2(toTarget.y, toTarget.x) * Mathf.Rad2Deg - 90f;
        if (Mathf.Abs(Mathf.DeltaAngle(flashController.GetCurrentFlashAngle(), targetAngle)) > 27.5f)
        {
            return;
        }
        doorInteractable.isLocked = false;
        Destroy(gameObject);
    }
}
