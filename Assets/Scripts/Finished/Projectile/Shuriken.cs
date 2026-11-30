using Mono.Cecil.Cil;
using UnityEngine;

public class Shuriken : Identity
{
    [Header("Shuriken Configuration")]
    [SerializeField] private BaseStatusEffect statusEffects;
    public float damage;

    private void Start()
    {
        Destroy(gameObject, 3f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<Enemy>(out var enemy) || collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            if (enemy)
            {
                enemy.TakeDamage(damage);

                if (statusEffects != null)
                {
                    enemy.ApplyEffect(statusEffects);
                }
            }
            
            Destroy(gameObject);
        }
    }
}
