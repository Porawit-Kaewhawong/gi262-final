using Unity.VisualScripting;
using UnityEngine;

public class Enemy : Character
{
    [Header("Enemy Drops Configuration")]
    [SerializeField] private GameObject[] DropableItems;

    [Header("Enemy Combat & Movement Configuration")]
    [SerializeField] private float damage = 10f;
    [SerializeField] private float jumpForce = 12.5f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;

    private float nextAttackTime;
    private float nextJumpTime;
    private Player player;

    private void Start()
    {
        player = FindAnyObjectByType<Player>();
    }

    void FixedUpdate()
    {
        if (isDead || isStun) return;

        Move();
    }

    public override void Move()
    {
        if (player == null)
        {
            player = FindAnyObjectByType<Player>();
            if (player == null) return;
        }

        if (player.isDead)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocityY);
            return;
        }

        float diffX = player.transform.position.x - transform.position.x;
        if (Mathf.Abs(diffX) < 0.25f)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocityY);
            return;
        }

        float dirX = Mathf.Sign(diffX);
        rb.linearVelocity = new Vector2(dirX * moveSpeed, rb.linearVelocityY);

        if (spriteRenderer != null)
        {
            if (dirX < 0f)
            {
                spriteRenderer.flipX = true;
            }
            else
            {
                spriteRenderer.flipX = false;
            }
        }

        if (IsGrounded() && Time.time >= nextJumpTime)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpForce);
            nextJumpTime = Time.time + 3f;
        }
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, 0.15f, groundLayer);
    }

    public override void TakeDamage(float damageAmount)
    {
        if (isDead) return;

        currentHealth = Mathf.Clamp(currentHealth - damageAmount, 0f, maxHealth);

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

            rb.linearVelocityX = 0;

            Debug.Log($"{name} is died");

            boxCollider.size = new Vector2(boxCollider.size.x / 3, boxCollider.size.y);
            transform.rotation = Quaternion.Euler(transform.rotation.x, transform.rotation.y, 90f);

            int random = Random.Range(0, DropableItems.Length);
            Instantiate(DropableItems[random], new Vector2(transform.position.x, transform.position.y + 0.5f), Quaternion.identity);

            WaveManager.Instance.RemoveEnemyFromList(gameObject);

            Destroy(gameObject, 1f);
        }
    }

    public void Attack(Player playerTarget)
    {
        if (isDead || isStun) return;

        if (Time.time >= nextAttackTime)
        {
            playerTarget.TakeDamage(damage);
            nextAttackTime = Time.time + 1f;
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (isDead || isStun) return;

        if (collision.TryGetComponent<Player>(out var playerHit))
        {
            Attack(player);
        }
    }
}
