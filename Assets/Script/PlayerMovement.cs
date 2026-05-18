using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class PlayerMovement : MonoBehaviour
{
    [Header("Jump")]
    public float jump = 7f;
    public float jumpAnimLockTime = 0.12f;

    [Header("Jump Assist")]
    public float coyoteTime = 0.15f;   // 離開地板後，短時間內仍允許跳
    private float coyoteTimer = 0f;

    [Header("Ground Check")]
    public Transform[] groundChecks;
    public float groundCheckRadius = 0.25f;
    public LayerMask groundLayer;

    [Header("Roll")]
    public float rollSpeed = 5f;

    [Header("Layers")]
    public string playerLayerName = "Player";
    public string clothesPileLayerName = "ClothesPile";

    [Header("Animator")]
    public Animator animator;

    [Header("Visual")]
    public SpriteRenderer visualRenderer;
    public SortingGroup visualSortingGroup;
    public int normalOrderInLayer = 10;
    public int behindOrderInLayer = 2;

    private Rigidbody2D rb;
    private PlayerSFX playerSFX;

    private bool isRolling = false;
    public bool IsRolling => isRolling;

    private bool jumpPressed = false;
    private bool isGrounded = false;
    private bool isJumpStarting = false;

    private Coroutine jumpLockCoroutine;

    private int playerLayer;
    private int clothesPileLayer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerSFX = GetComponent<PlayerSFX>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (visualSortingGroup == null)
            visualSortingGroup = GetComponentInChildren<SortingGroup>();

        if (visualRenderer == null)
            visualRenderer = GetComponentInChildren<SpriteRenderer>();

        playerLayer = LayerMask.NameToLayer(playerLayerName);
        clothesPileLayer = LayerMask.NameToLayer(clothesPileLayerName);

        // 保險：每次場景開始時，都先恢復 Player 和 ClothesPile 的碰撞
        if (playerLayer != -1 && clothesPileLayer != -1)
            Physics2D.IgnoreLayerCollision(playerLayer, clothesPileLayer, false);

        isRolling = false;
        jumpPressed = false;
        isJumpStarting = false;
        coyoteTimer = 0f;

        SetVisualFront();
    }

    void Start()
    {
        if (animator != null)
        {
            animator.ResetTrigger("Roll");
            animator.ResetTrigger("Jump");
            animator.Play("Run", 0, 0f);
        }
    }

    void Update()
    {
        bool rawGrounded = CheckGrounded();

        // Coyote Time：只要剛剛還在地板上，就保留一點點可跳時間
        if (rawGrounded)
        {
            coyoteTimer = coyoteTime;
        }
        else
        {
            coyoteTimer -= Time.deltaTime;
        }

        isGrounded = isJumpStarting ? false : rawGrounded;

        HandleJumpInput();
        HandleRollInput(rawGrounded);

        if (animator != null)
        {
            animator.SetBool("isGrounded", isGrounded);
            animator.SetFloat("yVelocity", rb.linearVelocity.y);
        }

        HandleRunSFX();
    }

    void FixedUpdate()
    {
        if (isRolling)
        {
            rb.linearVelocity = new Vector2(rollSpeed, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }

        if (jumpPressed)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jump);
            jumpPressed = false;
        }
    }

    private void HandleJumpInput()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            // 不再只看 rawGrounded，而是看 coyoteTimer
            if (coyoteTimer > 0f)
            {
                jumpPressed = true;
                coyoteTimer = 0f;

                if (isRolling)
                    EndRoll(false);

                StartJumpAnim();

                if (playerSFX != null)
                {
                    playerSFX.StopRunSFX();
                    playerSFX.PlayJumpSFX();
                }
            }
        }
    }

    private void HandleRollInput(bool rawGrounded)
    {
        if (Keyboard.current == null)
            return;

        bool holdingDown =
            Keyboard.current.downArrowKey.isPressed ||
            Keyboard.current.sKey.isPressed;

        // 按住下鍵，而且在地面上，才開始翻滾
        if (holdingDown && rawGrounded)
        {
            if (!isRolling)
                StartRoll();
        }
        else
        {
            if (isRolling)
                EndRoll();
        }
    }

    private void HandleRunSFX()
    {
        if (playerSFX == null)
            return;

        if (isGrounded && !isRolling)
        {
            playerSFX.PlayRunSFX();
        }
        else
        {
            playerSFX.StopRunSFX();
        }
    }

    private void StartJumpAnim()
    {
        if (jumpLockCoroutine != null)
            StopCoroutine(jumpLockCoroutine);

        isJumpStarting = true;
        jumpLockCoroutine = StartCoroutine(JumpLockCoroutine());

        if (animator != null)
        {
            animator.ResetTrigger("Roll");
            animator.ResetTrigger("Jump");
            animator.Play("Jump", 0, 0f);
        }
    }

    private IEnumerator JumpLockCoroutine()
    {
        yield return new WaitForSeconds(jumpAnimLockTime);

        isJumpStarting = false;
        jumpLockCoroutine = null;
    }

    private bool CheckGrounded()
    {
        if (groundChecks == null || groundChecks.Length == 0)
            return false;

        foreach (Transform check in groundChecks)
        {
            if (check == null)
                continue;

            Collider2D hitGround = Physics2D.OverlapCircle(
                check.position,
                groundCheckRadius,
                groundLayer
            );

            if (hitGround != null)
                return true;
        }

        return false;
    }

    public void StartRoll()
    {
        if (isRolling)
            return;

        if (!CheckGrounded())
            return;

        if (jumpLockCoroutine != null)
        {
            StopCoroutine(jumpLockCoroutine);
            jumpLockCoroutine = null;
        }

        isJumpStarting = false;
        jumpPressed = false;
        isRolling = true;

        if (playerSFX != null)
        {
            playerSFX.StopRunSFX();
            playerSFX.PlayRollSFX();
        }

        if (animator != null)
        {
            animator.ResetTrigger("Jump");
            animator.ResetTrigger("Roll");
            animator.Play("Roll", 0, 0f);
        }

        if (playerLayer != -1 && clothesPileLayer != -1)
            Physics2D.IgnoreLayerCollision(playerLayer, clothesPileLayer, true);
    }

    private void EndRoll(bool goBackToRun = true)
    {
        if (!isRolling)
            return;

        if (playerLayer != -1 && clothesPileLayer != -1)
            Physics2D.IgnoreLayerCollision(playerLayer, clothesPileLayer, false);

        isRolling = false;

        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

        SetVisualFront();

        if (goBackToRun && animator != null && CheckGrounded())
            animator.Play("Run", 0, 0f);
    }

    private void SetVisualFront()
    {
        if (visualSortingGroup != null)
        {
            visualSortingGroup.sortingOrder = normalOrderInLayer;
        }
        else if (visualRenderer != null)
        {
            visualRenderer.sortingOrder = normalOrderInLayer;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (groundChecks == null)
            return;

        Gizmos.color = Color.red;

        foreach (Transform check in groundChecks)
        {
            if (check != null)
            {
                Gizmos.DrawWireSphere(check.position, groundCheckRadius);
            }
        }
    }
}