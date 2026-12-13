using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerVisuals : MonoBehaviour
{
    [SerializeField] private ItemSlot inventorySlot;
    private Image slotImage;
    [SerializeField] private float inventoryVisibilityDistance;
    [SerializeField] private Animator animator;

    void Start()
    {
        slotImage = inventorySlot.GetComponent<Image>();

        inventorySlot.OnSlotOccupied += Grab;
        inventorySlot.OnSlotUnoccupied += Ungrab;
    }

    void Update()
    {
        // hide/show inventory slot when the pointer is close
        slotImage.enabled = ((Pointer.rectTransform.position - transform.position).magnitude < inventoryVisibilityDistance);
    }

    private void Grab()
    {
        animator.SetBool("IsGrabbing", true);
    }

    private void Ungrab()
    {
        animator.SetBool("IsGrabbing", false);
    }
}
