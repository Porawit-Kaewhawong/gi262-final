using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Character : Identity
{
    [Header("Character Configuration")]
    [SerializeField] protected float maxHealth = 100f;
    [SerializeField] protected float currentHealth;
    [SerializeField] protected float moveSpeed = 10f;
    [SerializeField] protected float baseSpeed;
    [SerializeField] protected bool isStun = false;
    [SerializeField] public bool isDead = false;
    protected BoxCollider2D boxCollider;
    protected Rigidbody2D rb;

    [Header("Sprite-Related Configuration")]
    [SerializeField] protected SpriteRenderer spriteRenderer;
    [SerializeField] protected SpriteRenderer spriteRenderer2nd;
    [SerializeField] private Material flashMaterial;
    [SerializeField] private float flashEffectDuration = 0.1f;
    private Material originalFlashMaterial;
    private Material originalFlashMaterial2nd;

    [Header("World-Space Canvas Configuration")]
    [SerializeField] private Canvas canvas;
    [SerializeField] private GameObject buffIconPrefab;


    [Header("Status Effects")]
    [SerializeField] private List<BaseStatusEffect> activeEffects = new List<BaseStatusEffect>();
    [SerializeField] private Dictionary<BaseStatusEffect, GameObject> buffIcons = new Dictionary<BaseStatusEffect, GameObject>();

    [Header("Coroutines")]
    protected Coroutine takeDamageCoroutine;
    protected Coroutine poisonCoroutine;
    protected Coroutine speedCoroutine;
    protected Coroutine stunCoroutine;

    protected override void Awake()
    {
        base.Awake();

        currentHealth = maxHealth;
        baseSpeed = moveSpeed;
        originalFlashMaterial = spriteRenderer.material;

        if (spriteRenderer2nd != null)
        {
            originalFlashMaterial2nd = spriteRenderer2nd.material;
        }
        
        boxCollider = GetComponent<BoxCollider2D>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (isStun) return;
    }

    public virtual void Move() { }

    public virtual void TakeDamage(float damageAmount)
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

            Debug.Log($"{name} is died");

            boxCollider.size = new Vector2(boxCollider.size.x / 3, boxCollider.size.y);
            transform.rotation = Quaternion.Euler(transform.rotation.x, transform.rotation.y, 90f);

            Destroy(gameObject, 1f);
        }
    }

    protected IEnumerator FlashEffect()
    {
        spriteRenderer.material = flashMaterial;

        if (spriteRenderer2nd != null)
        {
            spriteRenderer2nd.material = flashMaterial;
        }

        yield return new WaitForSeconds(flashEffectDuration);

        spriteRenderer.material = originalFlashMaterial;

        if (spriteRenderer2nd != null)
        {
            spriteRenderer2nd.material = originalFlashMaterial2nd;
        }

        takeDamageCoroutine = null;
    }

    public void ApplyEffect(BaseStatusEffect effect)
    {
        if (isDead) return;

        if (effect != null)
        {
            if (effect is Poison poison)
            {
                RestartRoutine(ref poisonCoroutine, PoisonEffect(poison), poison);
            }
            else if (effect is Speed speed)
            {
                RestartRoutine(ref speedCoroutine, SpeedEffect(speed), speed);
            }
            else if (effect is Stun stun)
            {
                RestartRoutine(ref stunCoroutine, StunEffect(stun), stun);
            }
        }
        else
        {
            Debug.Log($"{effect} is null");
        }
    }

    protected void RestartRoutine(ref Coroutine coroutine, IEnumerator enumerator, BaseStatusEffect effect)
    {
        if (coroutine != null)
        {
            StopCoroutine(coroutine);
            coroutine = null;
        }

        if (!activeEffects.Contains(effect))
        {
            activeEffects.Add(effect);
        }

        coroutine = StartCoroutine(enumerator);
    }

    protected void DisplayBuffIcon(BaseStatusEffect statusEffect, GameObject icon)
    {
        RemoveBuffIcon(statusEffect);

        GameObject buffIcon = Instantiate(icon, canvas.transform, false);

        buffIcons[statusEffect] = buffIcon;

        Image buffIconImage = buffIcon.GetComponentInChildren<Image>();
        if (buffIconImage != null)
        {
            buffIconImage.color = statusEffect.buffColor;
        }
    }

    protected void RemoveBuffIcon(BaseStatusEffect statusEffect)
    {
        if (buffIcons.TryGetValue(statusEffect, out GameObject buffIcon))
        {
            if (buffIcon != null)
            {
                Destroy(buffIcon);
            }
        }

        buffIcons.Remove(statusEffect);
    }

    protected IEnumerator PoisonEffect(Poison poisonEffect)
    {
        Debug.Log("Poison Effect Started");

        DisplayBuffIcon(poisonEffect, buffIconPrefab);

        float timer = 0f;

        while (timer < poisonEffect.duration)
        {
            TakeDamage(poisonEffect.damagePerTick);

            if (currentHealth <= 0f) break;

            yield return new WaitForSeconds(poisonEffect.tickInterval);
            timer += poisonEffect.tickInterval;
        }

        Debug.Log("Poison Effect Stopped");

        if (activeEffects.Contains(poisonEffect))
        {
            activeEffects.Remove(poisonEffect);
        }

        RemoveBuffIcon(poisonEffect);

        poisonCoroutine = null;
    }

    protected IEnumerator SpeedEffect(Speed speedEffect)
    {
        moveSpeed = baseSpeed * speedEffect.speedMultiplier;

        DisplayBuffIcon(speedEffect, buffIconPrefab);

        Debug.Log($"Speed Effect Applied, Move Speed: {moveSpeed}");

        yield return new WaitForSeconds(speedEffect.duration);

        moveSpeed = baseSpeed;

        Debug.Log($"Speed Effect Ended, Move Speed: {moveSpeed}");

        if (activeEffects.Contains(speedEffect))
        {
            activeEffects.Remove(speedEffect);
        }

        RemoveBuffIcon(speedEffect);

        speedCoroutine = null;
    }

    protected IEnumerator StunEffect(Stun stunEffect)
    {
        isStun = true;

        DisplayBuffIcon(stunEffect, buffIconPrefab);

        Debug.Log("Stun Effect Started");

        yield return new WaitForSeconds(stunEffect.duration);

        isStun = false;

        Debug.Log("Stun Effect Ended");

        if (activeEffects.Contains(stunEffect))
        {
            activeEffects.Remove(stunEffect);
        }

        RemoveBuffIcon(stunEffect);

        stunCoroutine = null;
    }
}
