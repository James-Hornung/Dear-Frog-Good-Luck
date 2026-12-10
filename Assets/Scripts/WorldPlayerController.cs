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
    [SerializeField] private GameObject firstDialogue;
    [SerializeField] private GameObject lastDialogue;
    [SerializeField] private GameObject frogDialogue;

    [Header("Animation Variables")]
    [SerializeField] private Animator animator;
    [SerializeField] private RuntimeAnimatorController frogAnimatorController;
    [SerializeField] private RuntimeAnimatorController mouseAnimatorController;
    [SerializeField] private float moveThreshold = 0.01f;

    [Header("Player Interaction Variables")]
    [SerializeField] private InputActionReference interactAction;
    [SerializeField] private float range = 1f;
    [SerializeField] private LayerMask targetLayerMask;

    [Header("Interact UI")]
    [SerializeField] private TMP_Text interactionText;

    private GameManager gameManager;

    private IInteractable _currentInteractable;
    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Vector2 lastMoveDirection = Vector2.down;
    private bool isUsingMouseAnimations;

    private static readonly int MoveXHash = Animator.StringToHash("MoveX");
    private static readonly int MoveYHash = Animator.StringToHash("MoveY");
    private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");

    private void Awake()
    {
        gameManager = FindObjectOfType<GameManager>();

        rb = GetComponent<Rigidbody2D>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (animator != null && frogAnimatorController != null && animator.runtimeAnimatorController == null)
        {
            animator.runtimeAnimatorController = frogAnimatorController;
        }
    }

    void Start()
    {
        if (this.gameManager.choreVisited("Main World")) {
            Destroy(this.firstDialogue);
            Destroy(this.lastDialogue);
        }
        if (this.gameManager.isFrog() && !this.gameManager.frogDialogueHappend) {
            this.frogDialogue.SendMessage("go");
            this.gameManager.frogDialogueHappend = true;
        }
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
        if (this.lastDialogue != null) return;
        moveInput = (moveAction != null && moveAction.action != null)
            ? moveAction.action.ReadValue<Vector2>()
            : Vector2.zero;

        UpdateAnimatorParameters();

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
        if (this.lastDialogue != null) return;
        Vector2 targetVelocity = moveInput * moveSpeed;
        rb.velocity = Vector2.MoveTowards(
            rb.velocity,
            targetVelocity,
            acceleration * Time.fixedDeltaTime
        );
    }

    private void UpdateAnimatorParameters()
    {
        if (animator == null || animator.runtimeAnimatorController == null)
            return;

        bool isMoving = moveInput.sqrMagnitude > moveThreshold * moveThreshold;

        if (isMoving)
        {
            lastMoveDirection = moveInput.normalized;
        }

        animator.SetBool(IsMovingHash, isMoving);
        animator.SetFloat(MoveXHash, lastMoveDirection.x);
        animator.SetFloat(MoveYHash, lastMoveDirection.y);
    }

    public void SetCharacterAnimationSet(bool useMouseSet)
    {
        if (animator == null)
            return;

        isUsingMouseAnimations = useMouseSet;
        RuntimeAnimatorController targetController = useMouseSet
            ? mouseAnimatorController
            : frogAnimatorController;

        if (targetController != null && animator.runtimeAnimatorController != targetController)
        {
            animator.runtimeAnimatorController = targetController;
            animator.SetBool(IsMovingHash, moveInput.sqrMagnitude > moveThreshold * moveThreshold);
            animator.SetFloat(MoveXHash, lastMoveDirection.x);
            animator.SetFloat(MoveYHash, lastMoveDirection.y);
        }
    }

    public bool IsUsingMouseAnimations => isUsingMouseAnimations;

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