using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemSlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public static ItemSlot currentSelectedSlot;

    [SerializeField] private Color hoverColor;
    public bool isOccupied;


    private Image image;
    private Color originalColor;

    private void Awake()
    {
        image = GetComponent<Image>();
        originalColor = image.color;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        image.color = hoverColor;
        currentSelectedSlot = this;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        image.color = originalColor;
        currentSelectedSlot = null;
    }
}
