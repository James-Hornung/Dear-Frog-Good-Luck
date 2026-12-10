using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
public class InvitationManager : MonoBehaviour
{
    [Header("Invitation Spawning parameters")]
    [SerializeField] private Camera targetCamera;
    [SerializeField] private GameObject invitationPrefab;
    [SerializeField] private float spawnZ = 0f;
    [SerializeField] public int numberOfInvitations = 20;
    [SerializeField, Range(0f, 1f)] public float splitPercent = 0.5f;
    [SerializeField] public float timeToView = 10f;
    [SerializeField] public float timeToViewTwice = 3f;
    [SerializeField] public float noSpawnRadius = 3f;


    [Header("Triggers")]
    [SerializeField] private List<NotifyManagerOnTrigger> triggers = new();
    [SerializeField] private InputActionReference interactAction;

    [Header("Dialogue")]
    [SerializeField] private GameObject finalTutorialDialogue; // becomes null when dialogue is done

    [Header("Audio")]
    [SerializeField] private AudioClip sortSound;
    [SerializeField] private AudioClip flipSound;
    [SerializeField] private AudioSource audioSource;

    private int correct = 0;
    private int incorrect = 0;
    private int notSorted = 0;
    private bool gameStarted = false;
    private bool timerRunning = false;
    private bool initialViewActive = false;
    private bool isFlippedToHidden = false;
    private float remainingTimeToView;
    private Dictionary<int, GameObject> invitationMappings = new Dictionary<int, GameObject>();


    private GameManager gameManager;

    private void OnEnable()
    {
        foreach(var trigger in triggers)
        {
            if (trigger != null)
            {
                trigger.OnTriggered += HandleObjectTriggered;
            }
        }

        if (interactAction != null && interactAction.action != null)
            interactAction.action.Enable();
    }


    private void OnDisable()
    {
        foreach(var trigger in triggers)
        {
            if (trigger != null)
            {
                trigger.OnTriggered -= HandleObjectTriggered;
            }
        }
        if (interactAction != null && interactAction.action != null)
            interactAction.action.Disable();
    }
    void Awake()
    {
        gameManager = FindObjectOfType<GameManager>();

        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }
        interactAction.action.Disable();

        remainingTimeToView = timeToView;
        int splitThreshold = Mathf.FloorToInt(splitPercent * numberOfInvitations);
        float depthFromCamera = Mathf.Abs(spawnZ - targetCamera.transform.position.z);
        float radiusSq = noSpawnRadius * noSpawnRadius;

        for (int i = 0; i < numberOfInvitations; i++)
        {
            GameObject spawnedInvitation = null;
            Vector3 chosenPos = Vector3.zero;
            bool hasPosition = false;

            if (invitationMappings.Count == 0)
            {
                chosenPos = GetRandomWorldPos(depthFromCamera);
                hasPosition = true;
            }
            else
            {
                int failedPlacements = 0;
                const int maxAttempts = 100;

                while (failedPlacements < maxAttempts)
                {
                    Vector3 candidatePos = GetRandomWorldPos(depthFromCamera);
                    bool conflict = false;

                    foreach (GameObject invitation in invitationMappings.Values)
                    {
                        if (invitation == null) continue;

                        float dx = candidatePos.x - invitation.transform.position.x;
                        float dy = candidatePos.y - invitation.transform.position.y;

                        if (dx * dx + dy * dy < radiusSq)
                        {
                            conflict = true;
                            break;
                        }
                    }

                    if (!conflict)
                    {
                        chosenPos = candidatePos;
                        hasPosition = true;
                        break;
                    }

                    failedPlacements++;
                }
            }

            if (hasPosition)
            {
                spawnedInvitation = Instantiate(invitationPrefab, chosenPos, Quaternion.identity);
                notSorted++;
            }

            if (spawnedInvitation != null)
            {
                Invitation invitationComponent = spawnedInvitation.GetComponent<Invitation>();
                if (invitationComponent != null)
                {
                    bool isSpecialType = i <= splitThreshold;
                    invitationComponent.setType(isSpecialType);
                    invitationComponent.enabled = false;
                }

                invitationMappings.Add(i, spawnedInvitation);
            }
        }
    }

    private Vector3 GetRandomWorldPos(float depthFromCamera)
    {
        float vx = Random.Range(0.05f, 0.95f);
        float vy = Random.Range(0.4f, 0.95f);
        Vector3 worldPos = targetCamera.ViewportToWorldPoint(new Vector3(vx, vy, depthFromCamera));
        worldPos.z = spawnZ;
        return worldPos;
    }

    private void startGame()
    {
        this.gameManager.startHawkTimer();
        
        timerRunning = true;
        initialViewActive = true;
        isFlippedToHidden = false;
        gameManager.SetTimerSpeed(2f);

        foreach (var pair in invitationMappings)
        {
            if (pair.Value != null)
            {
                Invitation invitationComponent = pair.Value.GetComponent<Invitation>();
                if (invitationComponent != null)
                {
                    invitationComponent.enabled = true;
                }

                DragAndDrop dragComponent = pair.Value.GetComponent<DragAndDrop>();
                if (dragComponent != null)
                {
                    dragComponent.dragable = false;
                }
            }
        }
        remainingTimeToView = timeToView;
    }

    void Update()
    {
        if (!gameStarted && finalTutorialDialogue == null) {
            gameStarted = true;
            startGame();
        }

        if (notSorted == 0) {
            endChore();
        }

        //Debug.Log(gameManager.remainingTime);
        if (interactAction.action.WasPressedThisFrame() && this.finalTutorialDialogue == null)
        {
            initialViewActive = false;
            isFlippedToHidden = !isFlippedToHidden;
            remainingTimeToView = timeToViewTwice;
            timerRunning = true;

            if (isFlippedToHidden)
            {
                gameManager.ResetTimerSpeed();
            }
            else
            {
                gameManager.SetTimerSpeed(4f);
            }

            foreach (GameObject invitation in invitationMappings.Values)
            {
                invitation.GetComponent<Invitation>().toggleVisible();
                invitation.GetComponent<DragAndDrop>().dragable = isFlippedToHidden;
            }
            this.audioSource.PlayOneShot(this.flipSound);
        }


        if (!timerRunning)
        {
            return;
        }
        remainingTimeToView -= Time.deltaTime;
        if (remainingTimeToView <= 0f)
        {
            remainingTimeToView = 0f;
            timerRunning = false;

            if (initialViewActive)
            {
                initialViewActive = false;
                isFlippedToHidden = true;
                gameManager.ResetTimerSpeed();
                foreach (GameObject invitation in invitationMappings.Values)
                {
                    invitation.GetComponent<Invitation>().toggleVisible();
                    invitation.GetComponent<DragAndDrop>().dragable = true;

                }
            }
        }
    }

    void HandleObjectTriggered(NotifyManagerOnTrigger sourceTrigger, Collider2D intruder)
    {
        Transform parentTransform = intruder.transform.parent;
        GameObject invitationObject = parentTransform != null ? parentTransform.gameObject : intruder.gameObject;

        Invitation invite = invitationObject.GetComponent<Invitation>();
        if (invite == null)
        {
            invite = intruder.GetComponentInParent<Invitation>();
        }

        string boxName = sourceTrigger.name;
        // Debug.Log($"Triggered by {boxName} on {invitationObject.name} (Has Invitation: {invite != null})");

        if (invite != null)
        {
            if (
                (boxName == "Accept" && invite.approved) ||
                (boxName == "Reject" && !invite.approved)
                )
            {
                correct+=1;
            }else
            {
                incorrect+=1;
            }
            invitationObject.SetActive(false);
            notSorted--;
            this.audioSource.PlayOneShot(this.sortSound);

        }
        Debug.Log($"Correct: {correct}, Incorrect: {incorrect}, Not Sorted: {notSorted}");
    }

    void endChore() {
        this.gameManager.SendMessage("setMemoryGameScore", new Vector2(this.correct, this.incorrect));
        this.gameManager.ExitChoreToWorld();
    }
}