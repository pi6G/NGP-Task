using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Item : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private Image image;
    public ItemSlot originalSlot;

    private void Start()
    {
        image = GetComponent<Image>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        GrabItemFromSlot();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (ItemSlot.currentSelectedSlot == null) return;
        
        if (ItemSlot.currentSelectedSlot.isOccupied)
        {
            InsertInSlot(originalSlot);
        }
        else
        {
            InsertInSlot(ItemSlot.currentSelectedSlot);
        }

        image.raycastTarget = true;
        
    }

    // removes the item from the slot that is currently on and makes it follow the mouse
    private void GrabItemFromSlot()
    {
        originalSlot = transform.parent.GetComponent<ItemSlot>();
        ItemSlot.currentSelectedSlot.Unoccupy();

        transform.SetParent((Pointer.rectTransform));
        image.raycastTarget = false;
    }

    private void InsertInSlot(ItemSlot slot)
    {
        transform.SetParent(slot.transform);
        slot.Occupy();
        transform.localPosition = Vector3.zero;
    }
}
