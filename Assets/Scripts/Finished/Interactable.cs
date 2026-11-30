using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Interactable : Identity
{
    private static readonly List<Interactable> allInteractables = new();

    [Header("Interactable Configuration")]
    public float interactRange = 2.0f;
    public bool isInteractable = true;
    public bool autoInteract = false;

    protected virtual void OnEnable()
    {
        if (!allInteractables.Contains(this))
        {
            allInteractables.Add(this);
        }
    }

    protected virtual void OnDisable()
    {
        allInteractables.Remove(this);
    }

    public virtual void Interact(Player player)
    {
        if (!isInteractable || player == null) return;
    }

    private void Update()
    {
        SyncGridPosition();

        Player player = Player.Instance;
        if (!isInteractable || player == null || player.isDead) return;

        if (autoInteract)
        {
            float sqrDist = ((Vector2)transform.position - (Vector2)player.transform.position).sqrMagnitude;
            if (sqrDist <= interactRange * interactRange)
            {
                Interact(player);
            }
        }
    }

    public static Interactable FindTheClosest(Player player)
    {
        if (player == null || player.isDead) return null;

        Interactable closest = null;
        float bestSqrDist = float.MaxValue;
        Vector2 playerPos = player.transform.position;

        for (int i = allInteractables.Count - 1; i >= 0; i--)
        {
            Interactable item = allInteractables[i];
            if (item == null)
            {
                allInteractables.RemoveAt(i);
                continue;
            }

            if (!item.isInteractable || item.autoInteract) continue;

            float maxRange = item.interactRange;
            float sqrDist = ((Vector2)item.transform.position - playerPos).sqrMagnitude;

            if (sqrDist <= maxRange * maxRange && sqrDist < bestSqrDist)
            {
                bestSqrDist = sqrDist;
                closest = item;
            }
        }

        return closest;
    }
}