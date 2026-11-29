using System.Collections;
using UnityEngine;

public class CharacterTest : MonoBehaviour
{
    [Header("Character Configuration")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth;
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float baseSpeed;
    [SerializeField] private bool isStun;

    [Header("Coroutines")]
    private Coroutine poisonCoroutine;
    private Coroutine speedCoroutine;
    private Coroutine stunCoroutine;


    void Start()
    {
        currentHealth = maxHealth;
        baseSpeed = moveSpeed;
    }

    void Update()
    {
        if (isStun) return;
    }

    public void ApplyEffect(BaseStatusEffect effect)
    {
        if (effect != null)
        {
            if (effect is Poison poison)
            {
                RestartRoutine(ref poisonCoroutine, PoisonEffect(poison));
            }
            else if (effect is Speed speed)
            {
                RestartRoutine(ref speedCoroutine, SpeedEffect(speed));
            }
            else if (effect is Stun stun)
            {
                RestartRoutine(ref stunCoroutine, StunEffect(stun));
            }
        }
        else
        {
            Debug.Log($"{effect} is null");
        }
    }

    private void RestartRoutine(ref Coroutine coroutine, IEnumerator enumerator)
    {
        if (coroutine != null)
        {
            StopCoroutine(coroutine);
            coroutine = null;
        }

        coroutine = StartCoroutine(enumerator);
    }

    private IEnumerator PoisonEffect(Poison poisonEffect)
    {
        Debug.Log("Poison Effect Started");

        float timer = 0f;

        while (timer < poisonEffect.duration)
        {
            currentHealth = Mathf.Clamp(currentHealth - poisonEffect.damagePerTick, 0f, maxHealth);

            if (currentHealth <= 0f) break;

            yield return new WaitForSeconds(poisonEffect.tickInterval);
            timer += poisonEffect.tickInterval;
        }

        Debug.Log("Poison Effect Stopped");

        poisonCoroutine = null;
    }

    private IEnumerator SpeedEffect(Speed speedEffect)
    {
        moveSpeed = baseSpeed * speedEffect.speedMultiplier;

        Debug.Log($"Speed Effect Applied, Move Speed: {moveSpeed}");

        yield return new WaitForSeconds(speedEffect.duration);

        moveSpeed = baseSpeed;

        Debug.Log($"Speed Effect Ended, Move Speed: {moveSpeed}");

        speedCoroutine = null;
    }

    private IEnumerator StunEffect(Stun stunEffect)
    {
        isStun = true;

        Debug.Log("Stun Effect Started");

        yield return new WaitForSeconds(stunEffect.duration);

        isStun = false;

        Debug.Log("Stun Effect Ended");

        stunCoroutine = null;
    }
}
