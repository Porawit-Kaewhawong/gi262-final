using UnityEngine;

public class XPDrop : Interactable
{
    [Header("XP Drop Configuration")]
    public float xpDrop = 10f;

    public override void Interact(Player player)
    {
        if (!isInteractable || player == null)
        {
            return;
        }

        base.Interact(player);
        player.AddXP(this);
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isInteractable || other == null)
        {
            return;
        }

        Player player = other.GetComponentInParent<Player>();
        if (player != null)
        {
            Interact(player);
        }
    }
}
