using System.Collections;
using System.Xml.XPath;
using TMPro;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Player : Character
{
    public static Player Instance { get; private set; }

    [Header("Player Progression & Currency")]
    [SerializeField] public int coinCurrency = 0;
    [SerializeField] public int level = 1;
    [SerializeField] public float currentLevelXP = 0f;
    [SerializeField] private float nextLevelXP = 50f;
    [SerializeField] private float levelMultiplierXP = 1.5f;

    [Header("Player Checkpoint")]
    [SerializeField] private Vector2 checkpointPos;
    [SerializeField] private float playerRespawnTime = 3f;
    [SerializeField] private float penaltyMultiplier = 0.75f;

    [Header("Player Movement Configuration")]
    [SerializeField] private float jumpForce = 12.5f;
    [SerializeField] private bool canDoubleJump = false;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;
    private Vector2 inputValue;
    private InputAction moveAction;
    private InputAction jumpAction;

    [Header("Player Combat Configuration")]
    [SerializeField] private float projectileDamage = 25f;
    [SerializeField] public GameObject projectilePrefab;
    [SerializeField] private Transform throwPoint;
    [SerializeField] private float throwForce = 25f;
    [SerializeField] private float throwInterval = 0.25f;
    [SerializeField] private float immunityFrameDuration = 0.75f;
    private bool isInvulnerable;
    private float nextThrowTime;
    private InputAction attackAction;
    [SerializeField] private CinemachineCamera cinemachineCamera;
    [SerializeField] private Camera mainCamera;

    [Header("UI Configuration")]
    [SerializeField] private TextMeshProUGUI coinText;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private Image healthBar;

    [Header("Player Interact Configuration")]
    private InputAction interactAction;

    
    protected override void Awake()
    {
        base.Awake();

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        mainCamera = FindAnyObjectByType<Camera>();
        checkpointPos = transform.position;
        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
        attackAction = InputSystem.actions.FindAction("Attack");
        interactAction = InputSystem.actions.FindAction("interact");
    }

    void Update()
    {
        ReadInput();
    }

    private void FixedUpdate()
    {
        Move();
    }

    public override void Move()
    {
        if (isDead || isStun) return;

        rb.linearVelocity = new Vector2(inputValue.x * moveSpeed, rb.linearVelocityY);
    }

    private void ReadInput()
    {
        if (isDead || isStun) return;

        inputValue = moveAction.ReadValue<Vector2>();
        
        if (inputValue.x != 0f)
        {
            if (inputValue.x > 0f)
            {
                throwPoint.localPosition = new Vector2(boxCollider.size.x / 2, 0f);
                spriteRenderer.flipX = false;
            }
            else
            {
                throwPoint.localPosition = new Vector2(boxCollider.size.x / -2, 0);
                spriteRenderer.flipX = true;
            }
        }

        if (jumpAction.WasPressedThisFrame())
        {
            if (IsGrounded())
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                canDoubleJump = true;
            }
            else if (canDoubleJump)
            {
                canDoubleJump = false;

                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce * 0.9f);
            }
        }

        if (attackAction.WasPressedThisFrame() && Time.time >= nextThrowTime)
        {
            nextThrowTime = Time.time + throwInterval;

            Vector3 mouseScreen = Mouse.current.position.ReadValue();
            mouseScreen.z = Mathf.Abs(mainCamera.transform.position.z);
            Vector2 mouseWorld = mainCamera.ScreenToWorldPoint(mouseScreen);

            GameObject projectile = Instantiate(projectilePrefab, throwPoint.position, Quaternion.identity);
            
            Shuriken shuriken = projectile.GetComponent<Shuriken>();
            shuriken.damage = projectileDamage;

            Vector2 throwDirection = (mouseWorld - (Vector2)throwPoint.position).normalized;
            Rigidbody2D projectileRigidBody = projectile.GetComponent<Rigidbody2D>();

            if (projectileRigidBody != null)
            {
                projectileRigidBody.linearVelocity = throwDirection * throwForce;
            }
        }

        if (interactAction.WasPressedThisFrame())
        {
            Interactable target = Interactable.FindTheClosest(this);

            if (target != null)
            {
                target.Interact(this);
            }
        }
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, 0.15f, groundLayer);
    }

    public override void TakeDamage(float damageAmount)
    {
        if (isDead || isInvulnerable) return;

        StartCoroutine(ActivateImmunityFrame());

        currentHealth = Mathf.Clamp(currentHealth - damageAmount, 0f, maxHealth);

        UpdateHealthBar();

        if (takeDamageCoroutine != null)
        {
            StopCoroutine(takeDamageCoroutine);
            takeDamageCoroutine = null;
        }

        takeDamageCoroutine = StartCoroutine(FlashEffect());

        Debug.Log($"{name} took {damageAmount} damage, {name}'s current health: {currentHealth}");

        if (currentHealth <= 0f)
        {
            isDead = true;

            Debug.Log($"{name} is died");

            StartCoroutine(DiedAndRespawn());
        }
    }

    public IEnumerator ActivateImmunityFrame()
    {
        isInvulnerable = true;

        yield return new WaitForSeconds(immunityFrameDuration);

        isInvulnerable = false;
    }

    public void UpdateHealthBar()
    {
        healthBar.fillAmount = Mathf.Clamp01(currentHealth / maxHealth);
    }

    public void SetCheckPoint(Vector2 newPos)
    {
        checkpointPos = newPos;
    }

    private IEnumerator DiedAndRespawn()
    {
        rb.linearVelocityX = 0;

        boxCollider.size = new Vector2(boxCollider.size.x / 3, boxCollider.size.y);
        transform.rotation = Quaternion.Euler(transform.rotation.x, transform.rotation.y, 90f);

        yield return new WaitForSeconds(playerRespawnTime);

        boxCollider.size = new Vector2(boxCollider.size.x * 3, boxCollider.size.y);
        transform.rotation = Quaternion.Euler(transform.rotation.x, transform.rotation.y, 0f);

        currentLevelXP = Mathf.Max(0f, currentLevelXP * penaltyMultiplier);
        coinCurrency = Mathf.Max(0, (int)(coinCurrency * penaltyMultiplier));

        UpdateCurrencyUI();

        currentHealth = maxHealth;

        UpdateHealthBar();

        transform.position = checkpointPos;

        isDead = false;
    }

    public void UpdateCurrencyUI()
    {
        if (coinText != null)
        {
            coinText.text = $"Coins: {coinCurrency}";
        }
        if (levelText != null)
        {
            levelText.text = $"Level: {level}";
        }
    }

    public void Heal(Health health)
    {
        currentHealth = Mathf.Clamp(currentHealth + health.healAmount, 0f , maxHealth);
        UpdateHealthBar();
    }

    public void HealthIncrease(float amount)
    {
        maxHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth + amount, 0f, maxHealth);
        UpdateHealthBar();
    }

    public void AttackIncrease(float amount)
    {
        projectileDamage += amount;
    }

    public void AddCoins(Coin coin)
    {
        if (coin != null)
        {
            coinCurrency += coin.coinDrop;
        }

        UpdateCurrencyUI();
    }

    public void RemoveCoins(int amount)
    {
        coinCurrency -= amount;

        UpdateCurrencyUI();
    }

    public void AddXP(XPDrop xp)
    {
        if (xp != null)
        {
            currentLevelXP += xp.xpDrop;
        }
        
        while (currentLevelXP >= nextLevelXP && nextLevelXP > 0f)
        {
            currentLevelXP -= nextLevelXP;

            level++;

            nextLevelXP *= levelMultiplierXP;

            maxHealth += 10f;
            currentHealth = maxHealth;
            projectileDamage += 5f;
        }

        UpdateCurrencyUI();
    }

    public void RemoveLevel(int amount)
    {
        level -= amount;

        UpdateCurrencyUI();
    }

    public void RestorePlayerData()
    {
        mainCamera = FindAnyObjectByType<Camera>();
        cinemachineCamera = FindAnyObjectByType<CinemachineCamera>();
        cinemachineCamera.Follow = gameObject.transform;

        coinText = GameObject.Find("CoinCurrencyText").GetComponent<TextMeshProUGUI>();
        levelText = GameObject.Find("LevelCurrencyText").GetComponent<TextMeshProUGUI>();

        UpdateCurrencyUI();
    }
}