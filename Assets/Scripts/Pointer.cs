using UnityEngine;
using UnityEngine.InputSystem;

public class Pointer : MonoBehaviour
{
    public static RectTransform pointerTransform;

    private void Start()
    {
        pointerTransform = GetComponent<RectTransform>();
    }

    private void Update()
    {
        Vector3 mousePos = Mouse.current.position.ReadValue();
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);

        worldPos.z = transform.position.z;
        pointerTransform.position = worldPos;
    }
}
