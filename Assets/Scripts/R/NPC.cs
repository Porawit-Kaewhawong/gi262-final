using UnityEngine;

public class NPC : Interactable
{
    [Header("NPC Settings")]
    public DialogueUI dialogueUI;
    public bool isTalking = false;

    public override void Interact(Player player)
    {
        if (!isInteractable || player == null || dialogueUI == null) return;

        if (!isTalking)
        {
            isTalking = true;
            dialogueUI.StartDialogue(player, this);
        }
        else
        {
            dialogueUI.AdvanceOrClose(player, this);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (isTalking && other.GetComponent<Player>() != null && dialogueUI != null)
        {
            dialogueUI.CloseDialogue();
        }
    }
}