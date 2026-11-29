using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour
{
    [Header("Dialogue Nodes")]
    public DialogueNode combatTrueNode;
    public DialogueNode combatFalseNode;

    [Header("UI References")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;
    public Transform choicesContainer;
    public GameObject choiceButtonPrefab;
    public Button closeDialogueButton;
    public ShopUI linkedShopUI;

    private DialogueNode currentNode;
    private NPC activeNpc;
    private readonly List<GameObject> spawnedButtons = new List<GameObject>();

    private void Awake()
    {
        if (closeDialogueButton != null)
        {
            closeDialogueButton.onClick.RemoveAllListeners();
            closeDialogueButton.onClick.AddListener(CloseDialogue);
        }

        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }
    }

    public void StartDialogue(Player player, NPC npc = null)
    {
        activeNpc = npc;

        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(true);
        }

        DialogueNode startNode = (player != null && player.isInCombat) ? combatTrueNode : combatFalseNode;
        ShowNode(startNode);
    }

    public void ShowNode(DialogueNode node)
    {
        currentNode = node;
        ClearButtons();

        if (node == null)
        {
            CloseDialogue();
            return;
        }

        if (dialogueText != null)
        {
            dialogueText.text = node.text;
        }

        if (node.choices == null || node.choices.Count == 0) return;
        if (choiceButtonPrefab == null || choicesContainer == null) return;

        bool canOpenShop = Player.Instance != null && Player.Instance.AreAllEnemiesDefeated();

        for (int i = 0; i < node.choices.Count; i++)
        {
            DialogueChoice choice = node.choices[i];
            if (choice == null) continue;
            if (choice.opensShop && !canOpenShop) continue;

            GameObject btnObj = Instantiate(choiceButtonPrefab, choicesContainer);
            btnObj.SetActive(true);

            TextMeshProUGUI btnText = btnObj.GetComponentInChildren<TextMeshProUGUI>();
            if (btnText != null)
            {
                btnText.text = choice.choiceText;
            }

            Button btn = btnObj.GetComponent<Button>();
            if (btn != null)
            {
                DialogueChoice capturedChoice = choice; // ป้องกัน Closure Bug ใน Loop
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() => SelectChoice(capturedChoice));
            }

            spawnedButtons.Add(btnObj);
        }
    }

    private void SelectChoice(DialogueChoice choice)
    {
        if (choice == null) return;

        if (choice.opensShop)
        {
            OpenShop(linkedShopUI);
        }
        else if (choice.nextNode != null)
        {
            ShowNode(choice.nextNode);
        }
        else
        {
            CloseDialogue();
        }
    }

    public void AdvanceOrClose(Player player, NPC sourceNpc = null)
    {
        if (currentNode == null || currentNode.choices == null || currentNode.choices.Count == 0)
        {
            CloseDialogue();
        }
    }

    public void CloseDialogue()
    {
        ClearButtons();
        currentNode = null;

        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }

        if (activeNpc != null)
        {
            activeNpc.isTalking = false;
            activeNpc = null;
        }
    }

    public void OpenShop(ShopUI shopUI)
    {
        if (Player.Instance == null || !Player.Instance.AreAllEnemiesDefeated()) return;

        CloseDialogue();

        ShopUI targetShop = shopUI != null ? shopUI : linkedShopUI;
        if (targetShop != null)
        {
            targetShop.ShowShop();
        }
    }

    private void ClearButtons()
    {
        for (int i = 0; i < spawnedButtons.Count; i++)
        {
            if (spawnedButtons[i] != null)
            {
                Destroy(spawnedButtons[i]);
            }
        }
        spawnedButtons.Clear();
    }
}