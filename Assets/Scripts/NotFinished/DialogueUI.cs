using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour
{
    [Header("Dynamic Dialogue Lists")]
    public List<string> defaultDialogues = new List<string>
    {
        "Hello there."
    };

    public List<string> noKillDialogues = new List<string>
    {
        "There are still enemies nearby.",
        "Defeat all the enemies first, and I will open the shop."
    };

    public List<string> haskilledDialogues = new List<string>
    {
        "Thank you! You saved my life! What you want to buy?",
        "My shop is open now if you want to buy anything."
    };

    [Header("UI References")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;
    public Transform choicesContainer;
    public GameObject choiceButtonPrefab;
    public Button closeDialogueButton;
    public ShopUI linkedShopUI;

    private readonly Queue<string> dialogueQueue = new Queue<string>();
    private bool isSafeToOpenShop = false;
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
        dialogueQueue.Clear();

        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(true);
        }

        bool isFightingOrEnemiesLeft = (player != null && player.isInCombat) ||
                                       (player != null && !player.AreAllEnemiesDefeated());

        isSafeToOpenShop = !isFightingOrEnemiesLeft;
        List<string> sourceList = isFightingOrEnemiesLeft ? noKillDialogues : haskilledDialogues;

        if (sourceList != null)
        {
            for (int i = 0; i < sourceList.Count; i++)
            {
                dialogueQueue.Enqueue(sourceList[i]);
            }
        }

        AdvanceOrClose(player, npc);
    }

    public void AdvanceOrClose(Player player, NPC sourceNpc = null)
    {
        if (dialogueQueue.Count == 0)
        {
            CloseDialogue();
            return;
        }

        string currentLine = dialogueQueue.Dequeue();
        dialogueQueue.Enqueue(currentLine);

        RefreshUI(currentLine);
    }

    private void RefreshUI(string lineToDisplay)
    {
        ClearButtons();

        if (dialogueText != null)
        {
            dialogueText.text = lineToDisplay;
        }

        bool canShowChoices = isSafeToOpenShop &&
                              (Player.Instance != null && Player.Instance.AreAllEnemiesDefeated());

        if (canShowChoices && choiceButtonPrefab != null && choicesContainer != null)
        {
            CreateChoiceButton("Who are you?", () =>
            {
                ClearButtons();
                if (dialogueText != null)
                {
                    dialogueText.text = "I'm a merchant";
                }
            });

            CreateChoiceButton("Open Shop", () =>
            {
                OpenShop(linkedShopUI);
            });
        }
    }

    private void CreateChoiceButton(string label, UnityEngine.Events.UnityAction onClickAction)
    {
        GameObject btnObj = Instantiate(choiceButtonPrefab, choicesContainer);
        btnObj.SetActive(true);

        TextMeshProUGUI btnText = btnObj.GetComponentInChildren<TextMeshProUGUI>();
        if (btnText != null)
        {
            btnText.text = label;
        }

        Button btn = btnObj.GetComponent<Button>();
        if (btn != null)
        {
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(onClickAction);
        }

        spawnedButtons.Add(btnObj);
    }

    public void CloseDialogue()
    {
        ClearButtons();
        dialogueQueue.Clear();
        isSafeToOpenShop = false;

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