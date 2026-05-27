using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

[System.Serializable]
public class BagSlotData
{
    public ItemData item;
    public int count;
}

public class BagItemUI : MonoBehaviour
{
    [Header("背包格子父物体：拖 bag/panel/item 进来")]
    public Transform itemParent;

    [Header("初始物品")]
    public ItemData[] startItems;

    [Header("拖拽设置")]
    public Canvas rootCanvas;

    [Header("物品说明 UI")]
    public GameObject tooltipPanel;
    public TMP_Text tooltipNameText;
    public TMP_Text tooltipDescriptionText;
    public TMP_Text tooltipCountText;
    public Vector2 tooltipOffset = new Vector2(25f, -25f);

    private Image[] iconImages;
    private TMP_Text[] countTexts;
    private BagSlotData[] bagSlots;

    private int draggingIndex = -1;
    private GameObject dragIconObject;
    private Image dragIconImage;

    public event Action OnBagChanged;

    private void Awake()
    {
        InitSlots();
        InitStartItems();
        RefreshBag();

        HideTooltip();
    }

    private void InitSlots()
    {
        if (itemParent == null)
        {
            Debug.LogError("没有设置 itemParent，请把 bag/panel/item 拖进来！");
            return;
        }

        if (rootCanvas == null)
        {
            rootCanvas = itemParent.GetComponentInParent<Canvas>();
        }

        int slotCount = itemParent.childCount;

        iconImages = new Image[slotCount];
        countTexts = new TMP_Text[slotCount];
        bagSlots = new BagSlotData[slotCount];

        for (int i = 0; i < slotCount; i++)
        {
            bagSlots[i] = new BagSlotData();

            Transform slot = itemParent.GetChild(i);

            Image slotRaycastImage = slot.GetComponent<Image>();

            if (slotRaycastImage == null)
            {
                slotRaycastImage = slot.gameObject.AddComponent<Image>();
                slotRaycastImage.color = new Color(1, 1, 1, 0);
            }

            slotRaycastImage.raycastTarget = true;

            Transform iconTransform = slot.Find("Icon");

            if (iconTransform == null)
            {
                GameObject iconObj = new GameObject("Icon");
                iconObj.transform.SetParent(slot, false);
                iconObj.transform.SetAsLastSibling();

                RectTransform rect = iconObj.AddComponent<RectTransform>();
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
                rect.localScale = Vector3.one;

                Image iconImage = iconObj.AddComponent<Image>();
                iconImage.raycastTarget = false;
                iconImage.color = new Color(1, 1, 1, 0);

                iconImages[i] = iconImage;
            }
            else
            {
                Image iconImage = iconTransform.GetComponent<Image>();

                if (iconImage == null)
                {
                    iconImage = iconTransform.gameObject.AddComponent<Image>();
                }

                iconImage.raycastTarget = false;
                iconImages[i] = iconImage;
            }

            Transform countTransform = slot.Find("CountText");

            if (countTransform == null)
            {
                GameObject countObj = new GameObject("CountText");
                countObj.transform.SetParent(slot, false);
                countObj.transform.SetAsLastSibling();

                RectTransform countRect = countObj.AddComponent<RectTransform>();
                countRect.anchorMin = new Vector2(0.45f, 0f);
                countRect.anchorMax = new Vector2(1f, 0.45f);
                countRect.offsetMin = new Vector2(0, 0);
                countRect.offsetMax = new Vector2(-5, 0);
                countRect.localScale = Vector3.one;

                TextMeshProUGUI countText = countObj.AddComponent<TextMeshProUGUI>();
                countText.text = "";
                countText.fontSize = 22;
                countText.alignment = TextAlignmentOptions.BottomRight;
                countText.raycastTarget = false;

                countTexts[i] = countText;
            }
            else
            {
                TMP_Text countText = countTransform.GetComponent<TMP_Text>();

                if (countText == null)
                {
                    countText = countTransform.gameObject.AddComponent<TextMeshProUGUI>();
                }

                countText.raycastTarget = false;
                countTexts[i] = countText;
            }

            BagSlotUI slotUI = slot.GetComponent<BagSlotUI>();

            if (slotUI == null)
            {
                slotUI = slot.gameObject.AddComponent<BagSlotUI>();
            }

            slotUI.Init(this, i);
        }
    }

    private void InitStartItems()
    {
        if (startItems == null || bagSlots == null) return;

        for (int i = 0; i < startItems.Length; i++)
        {
            if (startItems[i] != null)
            {
                AddItem(startItems[i]);
            }
        }
    }

    public bool AddItem(ItemData itemData)
    {
        return AddItem(itemData, 1);
    }

    public bool AddItem(ItemData itemData, int amount)
    {
        if (itemData == null)
        {
            Debug.LogWarning("添加失败：物品数据为空！");
            return false;
        }

        if (amount <= 0) return false;

        if (GetCanAddCount(itemData) < amount)
        {
            Debug.LogWarning("背包空间不足，无法添加：" + itemData.itemName);
            return false;
        }

        int remain = amount;
        int maxStack = GetMaxStack(itemData);

        for (int i = 0; i < bagSlots.Length; i++)
        {
            if (remain <= 0) break;

            if (IsSameItem(bagSlots[i].item, itemData) && bagSlots[i].count < maxStack)
            {
                int canAdd = maxStack - bagSlots[i].count;
                int add = Mathf.Min(canAdd, remain);

                bagSlots[i].count += add;
                remain -= add;
            }
        }

        for (int i = 0; i < bagSlots.Length; i++)
        {
            if (remain <= 0) break;

            if (bagSlots[i].item == null || bagSlots[i].count <= 0)
            {
                int add = Mathf.Min(maxStack, remain);

                bagSlots[i].item = itemData;
                bagSlots[i].count = add;
                remain -= add;
            }
        }

        RefreshBag();
        OnBagChanged?.Invoke();

        return true;
    }

    private int GetCanAddCount(ItemData itemData)
    {
        if (itemData == null || bagSlots == null) return 0;

        int total = 0;
        int maxStack = GetMaxStack(itemData);

        for (int i = 0; i < bagSlots.Length; i++)
        {
            if (bagSlots[i].item == null || bagSlots[i].count <= 0)
            {
                total += maxStack;
            }
            else if (IsSameItem(bagSlots[i].item, itemData))
            {
                total += maxStack - bagSlots[i].count;
            }
        }

        return total;
    }

    public bool HasItem(ItemData itemData)
    {
        return GetItemCount(itemData) > 0;
    }

    public int GetItemCount(ItemData itemData)
    {
        if (itemData == null || bagSlots == null) return 0;

        int total = 0;

        for (int i = 0; i < bagSlots.Length; i++)
        {
            if (IsSameItem(bagSlots[i].item, itemData))
            {
                total += bagSlots[i].count;
            }
        }

        return total;
    }

    public bool RemoveItem(ItemData itemData)
    {
        return RemoveItem(itemData, 1);
    }

    public bool RemoveItem(ItemData itemData, int amount)
    {
        if (itemData == null || bagSlots == null) return false;
        if (amount <= 0) return false;

        if (GetItemCount(itemData) < amount)
        {
            return false;
        }

        int remain = amount;

        for (int i = 0; i < bagSlots.Length; i++)
        {
            if (remain <= 0) break;

            if (IsSameItem(bagSlots[i].item, itemData))
            {
                int remove = Mathf.Min(bagSlots[i].count, remain);

                bagSlots[i].count -= remove;
                remain -= remove;

                if (bagSlots[i].count <= 0)
                {
                    ClearSlot(i);
                }
            }
        }

        RefreshBag();
        OnBagChanged?.Invoke();

        return true;
    }

    public int SlotCount
    {
        get
        {
            return bagSlots == null ? 0 : bagSlots.Length;
        }
    }

    public ItemData GetItem(int index)
    {
        return GetItemAt(index);
    }

    public ItemData GetItemAt(int index)
    {
        if (bagSlots == null) return null;
        if (index < 0 || index >= bagSlots.Length) return null;

        return bagSlots[index].item;
    }

    public int GetCountAt(int index)
    {
        if (bagSlots == null) return 0;
        if (index < 0 || index >= bagSlots.Length) return 0;

        return bagSlots[index].count;
    }

    public bool IsSlotEmpty(int index)
    {
        if (bagSlots == null) return false;
        if (index < 0 || index >= bagSlots.Length) return false;

        return bagSlots[index].item == null || bagSlots[index].count <= 0;
    }

    public bool PutItemAt(int index, ItemData itemData)
    {
        if (bagSlots == null) return false;
        if (itemData == null) return false;
        if (index < 0 || index >= bagSlots.Length) return false;

        int maxStack = GetMaxStack(itemData);

        if (IsSlotEmpty(index))
        {
            bagSlots[index].item = itemData;
            bagSlots[index].count = 1;

            RefreshBag();
            OnBagChanged?.Invoke();

            return true;
        }

        if (IsSameItem(bagSlots[index].item, itemData) && bagSlots[index].count < maxStack)
        {
            bagSlots[index].count++;

            RefreshBag();
            OnBagChanged?.Invoke();

            return true;
        }

        return false;
    }

    public bool RemoveItemAt(int index, out ItemData removedItem)
    {
        removedItem = null;

        if (bagSlots == null) return false;
        if (index < 0 || index >= bagSlots.Length) return false;
        if (IsSlotEmpty(index)) return false;

        removedItem = bagSlots[index].item;

        bagSlots[index].count--;

        if (bagSlots[index].count <= 0)
        {
            ClearSlot(index);
        }

        RefreshBag();
        OnBagChanged?.Invoke();

        return true;
    }

    public bool SwapItems(int indexA, int indexB)
    {
        if (bagSlots == null) return false;
        if (indexA < 0 || indexA >= bagSlots.Length) return false;
        if (indexB < 0 || indexB >= bagSlots.Length) return false;

        if (indexA == indexB) return true;

        BagSlotData a = bagSlots[indexA];
        BagSlotData b = bagSlots[indexB];

        if (a.item != null && b.item != null && IsSameItem(a.item, b.item))
        {
            int maxStack = GetMaxStack(a.item);
            int canMove = maxStack - b.count;

            if (canMove > 0)
            {
                int move = Mathf.Min(canMove, a.count);

                b.count += move;
                a.count -= move;

                if (a.count <= 0)
                {
                    ClearSlot(indexA);
                }

                RefreshBag();
                OnBagChanged?.Invoke();

                return true;
            }
        }

        ItemData tempItem = a.item;
        int tempCount = a.count;

        a.item = b.item;
        a.count = b.count;

        b.item = tempItem;
        b.count = tempCount;

        RefreshBag();
        OnBagChanged?.Invoke();

        return true;
    }

    private void ClearSlot(int index)
    {
        if (bagSlots == null) return;
        if (index < 0 || index >= bagSlots.Length) return;

        bagSlots[index].item = null;
        bagSlots[index].count = 0;
    }

    private int GetMaxStack(ItemData item)
    {
        if (item == null) return 1;

        return Mathf.Max(1, item.maxStack);
    }

    private bool IsSameItem(ItemData a, ItemData b)
    {
        if (a == null || b == null) return false;

        if (a == b) return true;

        if (!string.IsNullOrEmpty(a.itemId) && !string.IsNullOrEmpty(b.itemId))
        {
            return a.itemId == b.itemId;
        }

        return a.itemName == b.itemName;
    }

    public void BeginDrag(int index, Vector2 screenPosition)
    {
        if (bagSlots == null) return;
        if (index < 0 || index >= bagSlots.Length) return;

        ItemData item = bagSlots[index].item;

        if (item == null || item.icon == null)
        {
            draggingIndex = -1;
            return;
        }

        HideTooltip();
        ClearDragIcon();

        draggingIndex = index;

        if (iconImages[index] != null)
        {
            iconImages[index].enabled = false;
        }

        CreateDragIcon(item.icon, index);
        UpdateDrag(screenPosition);
    }

    public void UpdateDrag(Vector2 screenPosition)
    {
        if (dragIconObject == null) return;

        RectTransform rect = dragIconObject.GetComponent<RectTransform>();
        rect.position = screenPosition;
    }

    public void DropToSlot(int targetIndex)
    {
        if (draggingIndex < 0) return;
        if (bagSlots == null) return;
        if (targetIndex < 0 || targetIndex >= bagSlots.Length) return;

        if (draggingIndex != targetIndex)
        {
            SwapItems(draggingIndex, targetIndex);
        }
        else
        {
            RefreshBag();
        }
    }

    public void EndDrag()
    {
        ClearDragIcon();

        draggingIndex = -1;

        RefreshBag();
    }

    private void CreateDragIcon(Sprite icon, int sourceIndex)
    {
        if (rootCanvas == null)
        {
            Debug.LogError("没有找到 Canvas，无法创建拖拽图标！");
            return;
        }

        ClearDragIcon();

        dragIconObject = new GameObject("Dragging Item Icon");
        dragIconObject.transform.SetParent(rootCanvas.transform, false);
        dragIconObject.transform.SetAsLastSibling();

        RectTransform rect = dragIconObject.AddComponent<RectTransform>();

        if (iconImages[sourceIndex] != null)
        {
            RectTransform sourceRect = iconImages[sourceIndex].GetComponent<RectTransform>();
            rect.sizeDelta = sourceRect.rect.size;
        }
        else
        {
            rect.sizeDelta = new Vector2(80, 80);
        }

        dragIconImage = dragIconObject.AddComponent<Image>();
        dragIconImage.sprite = icon;
        dragIconImage.color = Color.white;
        dragIconImage.raycastTarget = false;
    }

    private void ClearDragIcon()
    {
        if (dragIconObject != null)
        {
            Destroy(dragIconObject);
            dragIconObject = null;
            dragIconImage = null;
        }
    }

    public void RefreshBag()
    {
        if (iconImages == null || bagSlots == null) return;

        for (int i = 0; i < iconImages.Length; i++)
        {
            Image iconImage = iconImages[i];

            if (iconImage == null) continue;

            ItemData item = bagSlots[i].item;
            int count = bagSlots[i].count;

            if (item != null && item.icon != null && count > 0)
            {
                iconImage.sprite = item.icon;
                iconImage.color = Color.white;
                iconImage.enabled = true;

                if (countTexts != null && countTexts[i] != null)
                {
                    countTexts[i].text = count > 1 ? count.ToString() : "";
                    countTexts[i].enabled = count > 1;
                }
            }
            else
            {
                iconImage.sprite = null;
                iconImage.color = new Color(1, 1, 1, 0);
                iconImage.enabled = false;

                if (countTexts != null && countTexts[i] != null)
                {
                    countTexts[i].text = "";
                    countTexts[i].enabled = false;
                }
            }
        }
    }

    public void ShowTooltip(int index, Vector2 screenPosition)
    {
        if (draggingIndex >= 0) return;
        if (tooltipPanel == null) return;
        if (bagSlots == null) return;
        if (index < 0 || index >= bagSlots.Length) return;

        ItemData item = bagSlots[index].item;
        int count = bagSlots[index].count;

        if (item == null || count <= 0)
        {
            HideTooltip();
            return;
        }

        tooltipPanel.SetActive(true);

        if (tooltipNameText != null)
        {
            tooltipNameText.text = item.itemName;
        }

        if (tooltipDescriptionText != null)
        {
            tooltipDescriptionText.text = string.IsNullOrEmpty(item.description)
                ? "暂无描述"
                : item.description;
        }

        if (tooltipCountText != null)
        {
            tooltipCountText.text = "数量：" + count;
        }

        MoveTooltip(screenPosition);
    }

    public void MoveTooltip(Vector2 screenPosition)
    {
        if (tooltipPanel == null || !tooltipPanel.activeSelf) return;

        tooltipPanel.transform.position = screenPosition + tooltipOffset;
    }

    public void HideTooltip()
    {
        if (tooltipPanel != null)
        {
            tooltipPanel.SetActive(false);
        }
    }
}