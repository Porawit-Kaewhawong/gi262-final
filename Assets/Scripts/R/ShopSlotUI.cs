using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopSlotUI : MonoBehaviour
{
    public Image icon;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI priceText;
    public Button buyButton;

    private ShopItem currentItem;
    private ShopUI parentShop;

    public void SetUp(ShopItem item, ShopUI shop)
    {
        currentItem = item;
        parentShop = shop;
        if (item == null) return;

        if (icon != null)
        {
            icon.sprite = item.itemIcon;
            icon.color = item.costType == CurrencyType.LEVEL
                ? new Color(0.55f, 0.85f, 1f)
                : new Color(1f, 0.88f, 0.25f);
        }

        if (nameText != null)
        {
            nameText.text = item.itemName;
        }

        if (priceText != null)
        {
            priceText.text = item.costType == CurrencyType.LEVEL
                ? $"{item.levelCost} Level"
                : $"{item.price} Coins";
        }

        if (buyButton != null)
        {
            buyButton.onClick.RemoveAllListeners();
            buyButton.onClick.AddListener(OnClickBuy);
        }
    }

    public void OnClickBuy()
    {
        if (parentShop != null && currentItem != null)
        {
            parentShop.BuyItem(Player.Instance, currentItem);
        }
    }
}