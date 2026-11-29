using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class DialogueChoice
{
    public string choiceText;
    public DialogueNode nextNode;
    public bool opensShop;
}

[CreateAssetMenu(fileName = "NewDialogueNode", menuName = "Dialogue/Dialogue Node")]
public class DialogueNode : ScriptableObject
{
    [TextArea(2, 5)]
    public string text;
    public List<DialogueChoice> choices = new List<DialogueChoice>();
}