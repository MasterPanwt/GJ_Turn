using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance { get; private set; }
    private Vector2 startPos;
    public UnityEvent onPlayerDie;
    public enum Direction
    {
        Up, Down, Left, Right
    }

    public float moveSpeed = 6f;
    public Direction playerDirection { get; private set; }
    public bool isDead { get; private set; } = false;
    public bool canMove = true;
    public Vector2 moveInput { get; private set; }
    private Rigidbody2D rb;
    private PlayerFadeController pfc;
    public Animator anim { get; private set; }
    public PlayerStateMachine stateMachine { get; private set; }
    public PlayerIdleState idleState { get; private set; }
    public PlayerMoveState moveState { get; private set; }
    [SerializeField] private SettingBGM footstepPlayer;
    [SerializeField] private AudioSource footstepSource;
    [SerializeField] private AudioClip footstepClip;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        stateMachine = new PlayerStateMachine();
        idleState = new PlayerIdleState(stateMachine, this, "Idle");
        moveState = new PlayerMoveState(stateMachine, this, "Move");
    }

    private void Start()
    {
        startPos = transform.position;
        pfc = GetComponent<PlayerFadeController>();
        stateMachine.Init(idleState);
        footstepSource.volume = 0.3f;
    }

    private void Update()
    {
        moveInput = canMove ? new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized : Vector2.zero;
        if (pfc.fadeNum <= 50)
        {
            if (moveInput != Vector2.zero && !footstepSource.isPlaying)
            {
                footstepPlayer.PlaySound(footstepClip);
            }
            else if (moveInput == Vector2.zero && footstepSource.isPlaying)
            {
                footstepSource.Stop();
            }
        }
        else
        {
            if (footstepSource.isPlaying)
            {
                footstepSource.Stop();
            }
        }
        anim.SetInteger("Horizontal", canMove ? (int)Input.GetAxisRaw("Horizontal") : 0);
        anim.SetInteger("Vertical", canMove ? (int)Input.GetAxisRaw("Vertical") : 0);
        // 为方便Mirror检测，此处PlayerDirection均为实际方向的相反值
        if (anim.GetCurrentAnimatorStateInfo(0).IsName("Front"))
        {
            playerDirection = Direction.Up;
        }
        else if (anim.GetCurrentAnimatorStateInfo(0).IsName("Back"))
        {
            playerDirection = Direction.Down;
        }
        else if (anim.GetCurrentAnimatorStateInfo(0).IsName("Left"))
        {
            playerDirection = Direction.Right;
        }
        else
        {
            playerDirection = Direction.Left;
        }
        stateMachine.curState.Update();
    }

    public void SetVelocity(Vector2 _velocity)
    {
        rb.velocity = _velocity;
    }

    private IEnumerator PlayerDieRoutine()
    {
        SceneLoader.Instance.TransitionToScene(SceneManager.GetActiveScene().name);
        yield return new WaitForSeconds(1f);
        onPlayerDie?.Invoke();
        yield return new WaitForSeconds(1f);
        isDead = false;
        canMove = true;
    }

    public void PlayerDie()
    {
        isDead = true;
        canMove = false;
        StartCoroutine(PlayerDieRoutine());
    }

    public void ResetPlayer()
    {
        anim.SetInteger("Horizontal", 0);
        anim.SetInteger("Vertical", -1);
        stateMachine.Init(moveState);
        transform.position = startPos;
    }
}