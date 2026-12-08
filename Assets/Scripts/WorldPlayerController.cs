using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

[RequireComponent(typeof(Rigidbody2D))]
public class WorldPlayerController : MonoBehaviour
{
    [Header("Player Movement Variables")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] public float moveSpeed = 5f;
    [SerializeField] public float acceleration = 20f;

    [Header("Player Interaction Variables")]
    [SerializeField] private InputActionReference interactAction;
    [SerializeField] private float range = 1f;
    [SerializeField] private LayerMask targetLayerMask;

    [Header("Interact UI")]
    [SerializeField] private TMP_Text interactionText;

    private IInteractable _currentInteractable;
    private Rigidbody2D rb;
    private Vector2 moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        if (moveAction != null && moveAction.action != null)
            moveAction.action.Enable();

        if (interactAction != null && interactAction.action != null)
            interactAction.action.Enable();
    }

    private void OnDisable()
    {
        if (moveAction != null && moveAction.action != null)
            moveAction.action.Disable();

        if (interactAction != null && interactAction.action != null)
            interactAction.action.Disable();
    }

    private void Update()
    {
        moveInput = (moveAction != null && moveAction.action != null)
            ? moveAction.action.ReadValue<Vector2>()
            : Vector2.zero;

        _currentInteractable = ScanForInteract();

        if (_currentInteractable != null)
        {
            if (interactionText != null)
                interactionText.text = _currentInteractable.getInteractionText();

            if (interactAction != null && interactAction.action != null &&
                interactAction.action.WasPressedThisFrame())
            {
                _currentInteractable.Interact();
            }
        }
        else if (interactionText != null)
        {
            interactionText.text = "";
        }
    }

    private void FixedUpdate()
    {
        Vector2 targetVelocity = moveInput * moveSpeed;
        rb.velocity = Vector2.MoveTowards(
            rb.velocity,
            targetVelocity,
            acceleration * Time.fixedDeltaTime
        );
    }

    private IInteractable ScanForInteract()
    {
        IInteractable bestTarget = null;
        float closestDistance = float.MaxValue;

        for (int i = 0; i < 8; i++)
        {
            float angle = i * (Mathf.PI / 4f);
            Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));

            RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, range, targetLayerMask);
            Debug.DrawRay(transform.position, direction * range, hit.collider != null ? Color.green : Color.red, 0.25f);

            if (hit.collider == null)
                continue;

            if (!hit.collider.TryGetComponent(out IInteractable interactable))
                continue;

            if (hit.distance < closestDistance)
            {
                closestDistance = hit.distance;
                bestTarget = interactable;
            }
        }

        return bestTarget;
    }
}