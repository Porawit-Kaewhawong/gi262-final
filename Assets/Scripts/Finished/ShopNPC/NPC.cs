using UnityEngine;

public class NPC : Interactable
{
    [Header("NPC Settings")]
    public bool isTalking = false;

    public override void Interact(Player player)
    {
        if (!isInteractable || player == null || DialogueUI.Instance == null) return;

        if (!isTalking)
        {
            isTalking = true;
            DialogueUI.Instance.StartDialogue(this);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (isTalking && other.GetComponent<Player>() != null && DialogueUI.Instance != null)
        {
            DialogueUI.Instance.CloseDialogue();
            isTalking = false;
        }
    }
}