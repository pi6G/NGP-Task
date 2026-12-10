using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("REFERENCES")]
    private Rigidbody2D rb;
    [SerializeField] private Animator animator;

    [Header("PARAMETERS")]
    [SerializeField] private float speed;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        rb.linearVelocity = context.ReadValue<Vector2>().normalized * speed;
        animator.SetFloat("Speed", rb.linearVelocity.magnitude);

        if (rb.linearVelocityX < 0)
        {
            animator.transform.localScale = new Vector3(-1, 1, 1);
        }
        else if (rb.linearVelocityX > 0)
        {
            animator.transform.localScale = new Vector3(1, 1, 1);
        }
    }
}
