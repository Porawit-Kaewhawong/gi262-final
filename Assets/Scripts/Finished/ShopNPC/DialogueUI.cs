using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class DialogueUI : MonoBehaviour
{
    public static DialogueUI Instance { get; private set; }

    [Header("Dialogue Configuration")]
    public List<string> defaultDialogues = new();
    public List<string> noKillDialogues = new();
    public List<string> haskilledDialogues = new();

    [Header("UI Configuration")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;
    public Transform choicesContainer;
    public GameObject choiceButtonPrefab;
    public Button closeDialogueButton;
    public ShopUI linkedShopUI;
    public NPC currentNPC;

    private readonly Queue<string> dialogueQueue = new();
    private readonly List<GameObject> spawnedButtons = new();
    
    private void Awake()
    {
        Instance = this;

        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }
    }

    public void StartDialogue(NPC npc)
    {
        currentNPC = npc;

        dialogueQueue.Clear();

        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(true);
        }

        List<string> sourceList;

        if (WaveManager.Instance.isWaveCompleted)
        {
            sourceList = haskilledDialogues;
        }
        else
        {
            sourceList = noKillDialogues;
        }

        if (sourceList != null)
        {
            for (int i = 0; i < sourceList.Count; i++)
            {
                dialogueQueue.Enqueue(sourceList[i]);
            }
        }

        string currentLine = dialogueQueue.Dequeue();
        dialogueQueue.Enqueue(currentLine);

        if (dialogueText != null)
        {
            dialogueText.text = currentLine;
        }

        if (WaveManager.Instance.isWaveCompleted)
        {
            ShowChoiceButtons();
        }
    }

    private void ShowChoiceButtons()
    {
        ClearButtons();

        if (choiceButtonPrefab != null && choicesContainer != null)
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

    private void CreateChoiceButton(string label, UnityAction onClickAction)
    {
        GameObject buttonObject = Instantiate(choiceButtonPrefab, choicesContainer);
        TextMeshProUGUI buttonText = buttonObject.GetComponentInChildren<TextMeshProUGUI>();

        if (buttonText != null)
        {
            buttonText.text = label;
        }

        if (buttonObject.TryGetComponent<Button>(out var btn))
        {
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(onClickAction);
        }

        spawnedButtons.Add(buttonObject);
    }

    public void CloseDialogue()
    {
        ClearButtons();
        dialogueQueue.Clear();

        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }

        if (currentNPC != null)
        {
            currentNPC.isTalking = false;
            currentNPC = null;
        }
    }

    public void OpenShop(ShopUI shopUI)
    {
        if (Player.Instance == null && !WaveManager.Instance.isWaveCompleted) return;

        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }

        ShopUI targetShop;
        if (shopUI != null)
        {
            targetShop = shopUI;
        }
        else
        {
            targetShop = linkedShopUI;
        }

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