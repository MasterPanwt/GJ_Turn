using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorEnemyController : MonoBehaviour
{
    public static GameObject player { get; private set; }
    public static PlayerController playerController { get; private set; }
    public DoorInteractable doorInteractable { get; private set; }

    private void Awake()
    {
        if (player == null)
        {
            player = GameObject.Find("Player");
            playerController = player.GetComponent<PlayerController>();
            playerController.onDazzle.AddListener(CheckDazzle);
        }
        doorInteractable = GetComponentInParent<DoorInteractable>();
        if(doorInteractable == null)
        {
            Debug.LogWarning("No DoorInteractable");
        }
    }

    private void OnEnable()
    {
        if (playerController != null)
        {
            playerController.onDazzle.AddListener(CheckDazzle);
        }

        doorInteractable.isLocked = true;
    }

    private void OnDisable()
    {
        doorInteractable.isLocked = false;
        if (playerController != null)
        {
            playerController.onDazzle.AddListener(CheckDazzle);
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
        if (Mathf.Abs(Mathf.DeltaAngle(playerController.GetCurrentFlashAngle(), targetAngle)) > 27.5f)
        {
            return;
        }
        doorInteractable.isLocked = false;
        Destroy(gameObject);
    }
}
