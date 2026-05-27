using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public enum CraftingSlotType
{
    Bag,
    Material,
    Result
}

public class CraftingSlotUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
{
    public CraftingSlotType slotType;
    public int slotIndex;
    public Image iconImage;

    private CraftingUI craftingUI;

    public void Init(CraftingUI ui, CraftingSlotType type, int index, Image icon)
    {
        craftingUI = ui;
        slotType = type;
        slotIndex = index;
        iconImage = icon;
    }

    public void SetItem(ItemData item)
    {
        if (iconImage == null) return;

        if (item != null && item.icon != null)
        {
            iconImage.sprite = item.icon;
            iconImage.color = Color.white;
            iconImage.enabled = true;
        }
        else
        {
            iconImage.sprite = null;
            iconImage.color = new Color(1, 1, 1, 0);
            iconImage.enabled = false;
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (craftingUI == null) return;
        craftingUI.BeginDrag(this, eventData.position);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (craftingUI == null) return;
        craftingUI.UpdateDrag(eventData.position);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (craftingUI == null) return;
        craftingUI.EndDrag();
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (craftingUI == null) return;
        craftingUI.DropToSlot(this);
    }
}