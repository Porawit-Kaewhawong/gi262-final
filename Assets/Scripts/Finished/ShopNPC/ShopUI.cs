using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopUI : MonoBehaviour
{
    [Header("Shop Configuration")]
    public List<ShopItem> shopItems = new List<ShopItem>();
    public GameObject shopSlotPrefab;

    [Header("UI References")]
    public GameObject shopPanel;
    public Transform slotsContainer;
    public Button closeShopButton;
    private readonly List<GameObject> spawnedSlots = new List<GameObject>();

    [Header("Shop Items")]
    [SerializeField] private BaseStatusEffect speedEffect;
    [SerializeField] private GameObject poisonShurikenPrefab;
    [SerializeField] private GameObject stunShurikenPrefab;


    private void Awake()
    {
        if (shopPanel != null)
        {
            shopPanel.SetActive(false);
        }
    }

    public void SetUpShop()
    {
        for (int i = 0; i < spawnedSlots.Count; i++)
        {
            if (spawnedSlots[i] != null)
            {
                Destroy(spawnedSlots[i]);
            }
        }
        spawnedSlots.Clear();

        if (shopSlotPrefab == null || slotsContainer == null) return;

        for (int i = 0; i < shopItems.Count; i++)
        {
            ShopItem item = shopItems[i];
            if (item == null) continue;

            GameObject slotObj = Instantiate(shopSlotPrefab, slotsContainer);
            slotObj.SetActive(true);

            ShopSlotUI slotUI = slotObj.GetComponent<ShopSlotUI>();
            if (slotUI != null)
            {
                slotUI.SetUp(item, this);
            }

            spawnedSlots.Add(slotObj);
        }
    }

    public void BuyItem(Player player, ShopItem item)
    {
        if (player == null || item == null) return;

        if (item.costType == CurrencyType.COIN)
        {
            if (player.coinCurrency < item.price) return;
            player.coinCurrency -= item.price;
        }
        else if (item.costType == CurrencyType.LEVEL)
        {
            if (player.level <= item.levelCost) return;
            player.RemoveLevel(item.levelCost);
        }

        ApplyItemEffect(player, item);
        Player.Instance.UpdateCurrencyUI();
}

    public void ShowShop()
    {
        if (Player.Instance == null && !WaveManager.Instance.isWaveCompleted) return;

        SetUpShop();
        if (shopPanel != null)
        {
            shopPanel.SetActive(true);
        }
    }

    public void HideShop()
    {
        if (shopPanel != null)
        {
            shopPanel.SetActive(false);
        }

        DialogueUI.Instance.dialoguePanel.SetActive(true);
    }

    private void ApplyItemEffect(Player player, ShopItem item)
    {
        string itemName;

        if (string.IsNullOrEmpty(item.itemName))
        {
            itemName = "";
        }
        else
        {
            itemName = item.itemName.ToLower();
        }

        if (itemName.Contains("health") || itemName.Contains("potion"))
        {
            player.HealthIncrease(50f);
        }
        else if (itemName.Contains("speed"))
        {
            player.ApplyEffect(speedEffect);
        }
        else if (itemName.Contains("poison"))
        {
            player.projectilePrefab = poisonShurikenPrefab;
        }
        else if (itemName.Contains("stun"))
        {
            player.projectilePrefab = stunShurikenPrefab;
        }
        else
        {
            player.HealthIncrease(20f);
            player.AttackIncrease(5f);
        }
    }
}