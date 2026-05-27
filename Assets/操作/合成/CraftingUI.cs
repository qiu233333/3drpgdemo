using UnityEngine;
using UnityEngine.UI;

public class CraftingUI : MonoBehaviour
{
    [Header("合成页面")]
    public GameObject craftingPanel;

    [Header("合成材料格父物体，里面放9个格子")]
    public Transform materialParent;

    [Header("合成结果格")]
    public Transform resultSlotTransform;

    [Header("下面的背包格父物体，里面放7x4个格子")]
    public Transform bagParent;

    [Header("背包数据来源")]
    public BagItemUI bagItemUI;

    [Header("配方列表")]
    public RecipeData[] recipes;

    [Header("Canvas")]
    public Canvas rootCanvas;

    private CraftingSlotUI[] materialSlots;
    private CraftingSlotUI[] bagSlots;
    private CraftingSlotUI resultSlot;

    private ItemData[] materialItems = new ItemData[9];
    private ItemData resultPreview;

    private CraftingSlotUI draggingSource;
    private ItemData draggingItem;

    private GameObject dragIconObject;
    private Image dragIconImage;

    private void Start()
    {
        if (bagItemUI == null)
        {
            bagItemUI = FindFirstObjectByType<BagItemUI>();
        }

        if (rootCanvas == null)
        {
            rootCanvas = GetComponentInParent<Canvas>();
        }

        InitSlots();

        if (bagItemUI != null)
        {
            bagItemUI.OnBagChanged += RefreshAll;
        }

        RefreshAll();

        if (craftingPanel != null)
        {
            craftingPanel.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        if (bagItemUI != null)
        {
            bagItemUI.OnBagChanged -= RefreshAll;
        }
    }

    public void OpenCrafting()
    {
        if (craftingPanel != null)
        {
            craftingPanel.SetActive(true);
        }

        if (CursorManager.Instance != null)
        {
            CursorManager.Instance.ShowCursor("Crafting");
        }

        RefreshAll();
    }

    public void CloseCrafting()
    {
        if (craftingPanel != null)
        {
            craftingPanel.SetActive(false);
        }

        if (CursorManager.Instance != null)
        {
            CursorManager.Instance.HideCursor("Crafting");
        }
    }
    private void InitSlots()
    {
        materialSlots = InitSlotGroup(materialParent, CraftingSlotType.Material, 9);
        bagSlots = InitSlotGroup(bagParent, CraftingSlotType.Bag, 28);

        if (resultSlotTransform != null)
        {
            resultSlot = InitOneSlot(resultSlotTransform, CraftingSlotType.Result, 0);
        }
    }

    private CraftingSlotUI[] InitSlotGroup(Transform parent, CraftingSlotType type, int expectedCount)
    {
        if (parent == null)
        {
            Debug.LogError(type + " 的父物体没有设置！");
            return new CraftingSlotUI[0];
        }

        int count = parent.childCount;

        if (count != expectedCount)
        {
            Debug.LogWarning(parent.name + " 子物体数量是 " + count + "，期望是 " + expectedCount);
        }

        CraftingSlotUI[] slots = new CraftingSlotUI[count];

        for (int i = 0; i < count; i++)
        {
            slots[i] = InitOneSlot(parent.GetChild(i), type, i);
        }

        return slots;
    }

    private CraftingSlotUI InitOneSlot(Transform slot, CraftingSlotType type, int index)
    {
        Image raycastImage = slot.GetComponent<Image>();

        if (raycastImage == null)
        {
            raycastImage = slot.gameObject.AddComponent<Image>();
            raycastImage.color = new Color(1, 1, 1, 0);
        }

        raycastImage.raycastTarget = true;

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

            Image icon = iconObj.AddComponent<Image>();
            icon.raycastTarget = false;
            icon.color = new Color(1, 1, 1, 0);

            iconTransform = iconObj.transform;
        }

        Image iconImage = iconTransform.GetComponent<Image>();

        if (iconImage == null)
        {
            iconImage = iconTransform.gameObject.AddComponent<Image>();
        }

        iconImage.raycastTarget = false;

        CraftingSlotUI slotUI = slot.GetComponent<CraftingSlotUI>();

        if (slotUI == null)
        {
            slotUI = slot.gameObject.AddComponent<CraftingSlotUI>();
        }

        slotUI.Init(this, type, index, iconImage);

        return slotUI;
    }

    public void RefreshAll()
    {
        RefreshMaterialSlots();
        RefreshBagSlots();
        RefreshResultSlot();
    }

    private void RefreshMaterialSlots()
    {
        if (materialSlots == null) return;

        for (int i = 0; i < materialSlots.Length; i++)
        {
            ItemData item = i < materialItems.Length ? materialItems[i] : null;
            materialSlots[i].SetItem(item);
        }
    }

    private void RefreshBagSlots()
    {
        if (bagSlots == null || bagItemUI == null) return;

        for (int i = 0; i < bagSlots.Length; i++)
        {
            ItemData item = bagItemUI.GetItemAt(i);
            bagSlots[i].SetItem(item);
        }
    }

    private void RefreshResultSlot()
    {
        resultPreview = GetRecipeResult();

        if (resultSlot != null)
        {
            resultSlot.SetItem(resultPreview);
        }
    }

    private ItemData GetRecipeResult()
    {
        if (recipes == null) return null;

        for (int i = 0; i < recipes.Length; i++)
        {
            if (recipes[i] != null && recipes[i].Matches(materialItems))
            {
                return recipes[i].result;
            }
        }

        return null;
    }

    public void BeginDrag(CraftingSlotUI sourceSlot, Vector2 screenPosition)
    {
        draggingSource = null;
        draggingItem = GetItemFromSlot(sourceSlot);

        if (draggingItem == null || draggingItem.icon == null)
        {
            return;
        }

        draggingSource = sourceSlot;

        sourceSlot.SetItem(null);

        CreateDragIcon(draggingItem.icon, sourceSlot);
        UpdateDrag(screenPosition);
    }

    public void UpdateDrag(Vector2 screenPosition)
    {
        if (dragIconObject == null) return;

        RectTransform rect = dragIconObject.GetComponent<RectTransform>();
        rect.position = screenPosition;
    }

    public void EndDrag()
    {
        ClearDragIcon();

        draggingSource = null;
        draggingItem = null;

        RefreshAll();
    }

    public void DropToSlot(CraftingSlotUI targetSlot)
    {
        if (draggingSource == null) return;
        if (targetSlot == null) return;
        if (draggingItem == null) return;

        if (draggingSource == targetSlot)
        {
            RefreshAll();
            return;
        }

        bool success = false;

        if (draggingSource.slotType == CraftingSlotType.Bag &&
            targetSlot.slotType == CraftingSlotType.Material)
        {
            success = MoveBagToMaterial(draggingSource.slotIndex, targetSlot.slotIndex);
        }
        else if (draggingSource.slotType == CraftingSlotType.Material &&
                 targetSlot.slotType == CraftingSlotType.Bag)
        {
            success = MoveMaterialToBag(draggingSource.slotIndex, targetSlot.slotIndex);
        }
        else if (draggingSource.slotType == CraftingSlotType.Material &&
                 targetSlot.slotType == CraftingSlotType.Material)
        {
            success = SwapMaterialSlots(draggingSource.slotIndex, targetSlot.slotIndex);
        }
        else if (draggingSource.slotType == CraftingSlotType.Bag &&
                 targetSlot.slotType == CraftingSlotType.Bag)
        {
            success = SwapBagSlots(draggingSource.slotIndex, targetSlot.slotIndex);
        }
        else if (draggingSource.slotType == CraftingSlotType.Result &&
                 targetSlot.slotType == CraftingSlotType.Bag)
        {
            success = MoveResultToBag(targetSlot.slotIndex);
        }

        if (!success)
        {
            Debug.Log("当前格子不能放置该物品。");
        }

        RefreshAll();
    }

    private ItemData GetItemFromSlot(CraftingSlotUI slot)
    {
        if (slot == null) return null;

        switch (slot.slotType)
        {
            case CraftingSlotType.Bag:
                if (bagItemUI == null) return null;
                return bagItemUI.GetItemAt(slot.slotIndex);

            case CraftingSlotType.Material:
                if (slot.slotIndex < 0 || slot.slotIndex >= materialItems.Length) return null;
                return materialItems[slot.slotIndex];

            case CraftingSlotType.Result:
                return resultPreview;

            default:
                return null;
        }
    }

    private bool MoveBagToMaterial(int bagIndex, int materialIndex)
    {
        if (bagItemUI == null) return false;
        if (materialIndex < 0 || materialIndex >= materialItems.Length) return false;
        if (materialItems[materialIndex] != null) return false;

        bool removed = bagItemUI.RemoveItemAt(bagIndex, out ItemData removedItem);

        if (!removed || removedItem == null) return false;

        materialItems[materialIndex] = removedItem;
        return true;
    }

    private bool MoveMaterialToBag(int materialIndex, int bagIndex)
    {
        if (bagItemUI == null) return false;
        if (materialIndex < 0 || materialIndex >= materialItems.Length) return false;
        if (materialItems[materialIndex] == null) return false;
        if (!bagItemUI.IsSlotEmpty(bagIndex)) return false;

        ItemData item = materialItems[materialIndex];

        bool putSuccess = bagItemUI.PutItemAt(bagIndex, item);

        if (!putSuccess) return false;

        materialItems[materialIndex] = null;
        return true;
    }

    private bool SwapMaterialSlots(int indexA, int indexB)
    {
        if (indexA < 0 || indexA >= materialItems.Length) return false;
        if (indexB < 0 || indexB >= materialItems.Length) return false;

        ItemData temp = materialItems[indexA];
        materialItems[indexA] = materialItems[indexB];
        materialItems[indexB] = temp;

        return true;
    }

    private bool SwapBagSlots(int indexA, int indexB)
    {
        if (bagItemUI == null) return false;
        return bagItemUI.SwapItems(indexA, indexB);
    }

    private bool MoveResultToBag(int bagIndex)
    {
        if (bagItemUI == null) return false;
        if (resultPreview == null) return false;
        if (!bagItemUI.IsSlotEmpty(bagIndex)) return false;

        bool putSuccess = bagItemUI.PutItemAt(bagIndex, resultPreview);

        if (!putSuccess) return false;

        ClearMaterialItems();

        return true;
    }

    private void ClearMaterialItems()
    {
        for (int i = 0; i < materialItems.Length; i++)
        {
            materialItems[i] = null;
        }

        resultPreview = null;
    }

    private void CreateDragIcon(Sprite icon, CraftingSlotUI sourceSlot)
    {
        ClearDragIcon();

        if (rootCanvas == null)
        {
            Debug.LogError("没有设置 Root Canvas！");
            return;
        }

        dragIconObject = new GameObject("Crafting Drag Icon");
        dragIconObject.transform.SetParent(rootCanvas.transform, false);
        dragIconObject.transform.SetAsLastSibling();

        RectTransform rect = dragIconObject.AddComponent<RectTransform>();

        if (sourceSlot != null && sourceSlot.iconImage != null)
        {
            RectTransform sourceRect = sourceSlot.iconImage.GetComponent<RectTransform>();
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
        }

        dragIconObject = null;
        dragIconImage = null;
    }
}