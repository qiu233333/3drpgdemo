using UnityEngine;
using UnityEngine.EventSystems;

public class BagSlotUI : MonoBehaviour,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler,
    IDropHandler,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerMoveHandler
{
    private BagItemUI bagItemUI;
    private int slotIndex;

    public void Init(BagItemUI bag, int index)
    {
        bagItemUI = bag;
        slotIndex = index;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (bagItemUI == null) return;

        bagItemUI.HideTooltip();
        bagItemUI.BeginDrag(slotIndex, eventData.position);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (bagItemUI == null) return;

        bagItemUI.UpdateDrag(eventData.position);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (bagItemUI == null) return;

        bagItemUI.EndDrag();
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (bagItemUI == null) return;

        bagItemUI.DropToSlot(slotIndex);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (bagItemUI == null) return;

        bagItemUI.ShowTooltip(slotIndex, eventData.position);
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        if (bagItemUI == null) return;

        bagItemUI.MoveTooltip(eventData.position);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (bagItemUI == null) return;

        bagItemUI.HideTooltip();
    }
}