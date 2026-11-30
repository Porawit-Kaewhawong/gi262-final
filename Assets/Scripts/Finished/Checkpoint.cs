using UnityEngine;

public class Checkpoint : Interactable
{
    private static Checkpoint activeCheckpoint;

    [Header("Checkpoint Configuration")]
    public bool isActivated = false;
    private SpriteRenderer flagRenderer;

    protected override void Awake()
    {
        base.Awake();
        flagRenderer = GetComponentInChildren<SpriteRenderer>();
        UpdateVisualState();
    }

    public override void Interact(Player player)
    {
        if (!isInteractable || player == null || activeCheckpoint == this) return;

        if (activeCheckpoint != null)
        {
            activeCheckpoint.SetActivated(false);
        }

        activeCheckpoint = this;
        isActivated = true;

        player.SetCheckPoint(transform.position);
        UpdateVisualState();
    }

    private void SetActivated(bool activated)
    {
        isActivated = activated;
        UpdateVisualState();
    }

    private void UpdateVisualState()
    {
        if (flagRenderer == null)
        {
            flagRenderer = GetComponentInChildren<SpriteRenderer>();
        }
        if (flagRenderer != null)
        {
            if (isActivated)
            {
                flagRenderer.color = Color.green;
            }
            else
            {
                flagRenderer.color = Color.white;
            }
        }
    }
}
