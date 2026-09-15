using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.Android;

public class PlayerMove : MonoBehaviour
{
    [SerializeField] private float walkSpeed;
    [SerializeField] private float runSpeed;
    [SerializeField] private float runTime;
    [SerializeField] private float runCoolTime;
    [SerializeField] private float jumpForce;
    [SerializeField] private float rotateSpeed = 10f;
    [SerializeField] private AudioClip dash;

    [Header("ハードモードの設定")]
    [SerializeField] private float hWalkSpeed;
    [SerializeField] private float hRunSpeed;
    [SerializeField] private float hRunTime;
    [SerializeField] private float hRunCoolTime;

    Rigidbody rb;
    Vector2 inputVec;
    Vector3 movVec;
    private const float notSpeed = 0;
    PlayerParry parry;
    OverClock oc;
    Animator animator;
    AudioSource audioSource;
    LimitBreak lb;
    bool goJump = false;
    public bool isRun = false;
    bool isRunCoolTime = false;
    private bool isHardMode = false;

    void Awake()
    {
        // 初期化
        rb = GetComponent<Rigidbody>();
        parry = GetComponent<PlayerParry>();
        oc = GetComponent<OverClock>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        lb = GetComponent<LimitBreak>();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "hardmode")
        {
            isHardMode = true;
        }
        else
        {
            isHardMode = false;
        }
    }

    // Input System コールバック
    private void OnMove(InputValue value) => inputVec = value.Get<Vector2>();
    private void OnJump(InputValue value) => goJump = true;
    private void OnSprint(InputValue value)
    {
        // ダッシュ実行判定
        if (!value.isPressed) return; 
        if (isRun || isRunCoolTime) return;
        StartCoroutine(Run());
    }

    void Update()
    {
        // 毎フレームの移動計算・回転・接地確認
        Move();
        Rotate();
        CheckGround();
    }

    private void FixedUpdate()
    {
        Jump();

        if (!isRun)
        {
            rb.linearVelocity = new Vector3(
                movVec.x,
                rb.linearVelocity.y,
                movVec.z
            );
        }
    }

    private void Move()
    {
        // 状態に応じた速度決定
        float baseSpeed = (lb.isLB, parry.notMove, parry.isParry) switch
        {
            (_, true, _) => notSpeed,    // 硬直中
            (false, _, true) => notSpeed, // パリィ中硬直
            _ => walkSpeed    // 歩き
        };

        // ベクトル計算
        float speed = baseSpeed * inputVec.magnitude;
        movVec = new Vector3(
        inputVec.x * speed,
        0,           
        inputVec.y * speed
        );

        // アニメーション速度更新
        float animSpeed = Mathf.Abs(speed);
        animator.SetFloat("AnimSpeed", animSpeed);
    }

    private IEnumerator Run()
    {
        audioSource.PlayOneShot(dash);

        isRun = true;
        animator.SetBool("IsRun", true);

        float dashSpeed = oc.IsOC.CurrentValue ? oc.oCSpeed : runSpeed;
        float timer = 0f;

        while (timer < runTime)
        {
            rb.linearVelocity =
                transform.forward * dashSpeed +
                Vector3.up * rb.linearVelocity.y;

            timer += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        isRun = false;
        animator.SetBool("IsRun", false);

        isRunCoolTime = true;

        float coolTime = oc.IsOC.CurrentValue ? oc.oCCoolTime : runCoolTime;
        yield return new WaitForSeconds(coolTime);

        isRunCoolTime = false;
    }

    private void Rotate()
    {
        // 移動方向へ回転
        Vector3 lookDir = new Vector3(movVec.x, 0, movVec.z);
        if (lookDir.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(lookDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * rotateSpeed);
        }
    }

    private bool CheckGround()
    {
        // 接地判定
        return Physics.Linecast(
            transform.position + (Vector3.up * 0.01f),
            transform.position - (Vector3.up * 0.2f)
        );
    }

    private void Jump()
    {
        // ジャンプ実行
        if (goJump)
        {
            if (CheckGround())
            {
                rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            }
            goJump = false;
        }
    }
}