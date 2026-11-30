using UnityEngine;

public class Health : Interactable
{
    [Header("Health Pickup Settings")]
    public int healAmount = 25;

    public override void Interact(Player player)
    {
        if (!isInteractable || player == null) return;

        base.Interact(player);
        player.Heal(this);
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isInteractable || other == null) return;

        if (other.TryGetComponent<Player>(out var player))
        {
            Interact(player);
        }
    }
}
