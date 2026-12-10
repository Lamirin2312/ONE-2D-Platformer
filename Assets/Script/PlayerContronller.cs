using UnityEngine;

public class PlayerContronller : MonoBehaviour
{
    [System.Serializable]
    public class PlayerSkinData
    {
        public string skinName;
        public RuntimeAnimatorController controller;
        public float bonusMoveSpeed = 0f;
        public float bonusJumpForce = 0f;
    }

    [Header("Cấu hình Skin & Chỉ số cộng thêm")]
    [SerializeField] private PlayerSkinData[] skins;

    [Header("Chỉ số gốc của nhân vật")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 15f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform groundCheck;

    private float currentMoveSpeed;
    private float currentJumpForce;
    private bool isGrounded;
    private Animator animator;
    private Rigidbody2D rb;
    private GameManager gameManager;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        gameManager = FindAnyObjectByType<GameManager>();
    }

    private void Start()
    {
        ApplySelectedSkin();
    }

    private void ApplySelectedSkin()
    {
        // Khởi tạo bằng chỉ số gốc
        currentMoveSpeed = moveSpeed;
        currentJumpForce = jumpForce;

        int selectedSkin = PlayerPrefs.GetInt("SelectedSkin", 0);
        if (skins != null && selectedSkin >= 0 && selectedSkin < skins.Length)
        {
            PlayerSkinData activeSkin = skins[selectedSkin];

            if (activeSkin.controller != null)
            {
                animator.runtimeAnimatorController = activeSkin.controller;
            }

            currentMoveSpeed = moveSpeed + activeSkin.bonusMoveSpeed;
            currentJumpForce = jumpForce + activeSkin.bonusJumpForce;
        }

        Debug.Log($"Skin {selectedSkin} | Run: {currentMoveSpeed} | Jump: {currentJumpForce}");
    }

    private void Update()
    {
        if (Time.timeScale == 0f || (gameManager != null && (gameManager.IsGameOver() || gameManager.IsGameWin())))
            return;

        HandleMovement();
        HandleJump();
        UpdateAnimation();
    }

    private void HandleMovement()
    {
        float moveInput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * currentMoveSpeed, rb.linearVelocity.y);

        if (moveInput > 0) transform.localScale = new Vector3(1, 1, 1);
        else if (moveInput < 0) transform.localScale = new Vector3(-1, 1, 1);
    }

    private void HandleJump()
    {
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            AudioManager.Instance?.PlayJumpSound();
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, currentJumpForce);
        }
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);
    }

    private void UpdateAnimation()
    {
        bool isRunning = Mathf.Abs(rb.linearVelocity.x) > 0.1f;
        bool isJumping = !isGrounded;
        animator.SetBool("isRunning", isRunning);
        animator.SetBool("isJumping", isJumping);
    }
}