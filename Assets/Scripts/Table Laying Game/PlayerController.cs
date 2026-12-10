using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [System.Serializable]
    private struct PrefabNamePair {
        public Objects name;
        public GameObject prefab;
    }

    [SerializeField] private float speed = 4f;
    [SerializeField] private float acceleration = 20f;
    [SerializeField] private float moveThreshold = 0.01f;
    [SerializeField] private InputActionReference move;
    [SerializeField] private GameObject tutorialDialogue;
    [SerializeField] private GameObject finalTutorialDialogue;
    [SerializeField] private AudioClip pickupSound;
    [SerializeField] private AudioClip putDownSound;
    [SerializeField] private List<PrefabNamePair> objectPrefabs;
    private Dictionary<Objects, GameObject> objectPrefabsDict;

    [SerializeField] private Animator animator;

    private GameManager gameManager;

    private Rigidbody2D rBody;
    private AudioSource audioSource;

    private Objects? currentlyHolding;
    private Transform child;
    private bool tryingToPlace;

    private InputAction interact;

    private Vector2 direction;
    private Vector2 lastMoveDirection = Vector2.down;

    private static float objectOffset = 0.75f;

    private bool tutorialDialogueDone;

    private static readonly int MoveXHash = Animator.StringToHash("MoveX");
    private static readonly int MoveYHash = Animator.StringToHash("MoveY");
    private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");

    void Awake() {
        this.gameManager = FindObjectOfType<GameManager>();

        this.rBody = this.GetComponent<Rigidbody2D>();
        this.audioSource = this.GetComponent<AudioSource>();

        if (this.animator == null)
            this.animator = this.GetComponentInChildren<Animator>();

        this.tutorialDialogueDone = false;

        this.objectPrefabsDict = new Dictionary<Objects, GameObject>();
        foreach (PrefabNamePair namePrehabPair in this.objectPrefabs)
        {
            this.objectPrefabsDict.Add(namePrehabPair.name, namePrehabPair.prefab);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        this.tryingToPlace = false;

        if (this.gameManager.isThisChoresFirstVisit()) {
            this.tutorialDialogue.SendMessage("go");
        } else {
            Destroy(this.finalTutorialDialogue);
        }
    }

    // Update is called once per frame
    void Update()
    {
        this.direction = move.action.ReadValue<Vector2>();
        UpdateAnimatorParameters();

        if (!this.tutorialDialogueDone && this.finalTutorialDialogue == null) {
            this.tutorialDialogueDone = true;
            this.gameManager.startHawkTimer();
        }
    }

    void FixedUpdate()
    {
        if (this.tutorialDialogueDone) {
            Vector2 targetVelocity = this.direction * this.speed;
            this.rBody.velocity = Vector2.MoveTowards(
                this.rBody.velocity,
                targetVelocity,
                this.acceleration * Time.fixedDeltaTime
            );
        }
        else {
            this.rBody.velocity = Vector2.zero;
        }
    }

    private void UpdateAnimatorParameters()
    {
        if (this.animator == null || this.animator.runtimeAnimatorController == null)
            return;

        bool isMoving = this.tutorialDialogueDone && this.direction.sqrMagnitude > this.moveThreshold * this.moveThreshold;

        if (isMoving)
        {
            this.lastMoveDirection = this.direction.normalized;
        }

        this.animator.SetBool(IsMovingHash, isMoving);
        this.animator.SetFloat(MoveXHash, this.lastMoveDirection.x);
        this.animator.SetFloat(MoveYHash, this.lastMoveDirection.y);
    }

    void OnCollisionEnter2D(Collision2D collision) {
        GameObject other = collision.gameObject;
        if (other.tag == "Placemat" && !this.tryingToPlace && this.currentlyHolding != null) {
            this.tryingToPlace = true;
            other.SendMessage("placementRequest", this.currentlyHolding);
        }
    }

    public void pickupObject(Objects objectName) {
        if (this.child != null) {
            Destroy(this.child.gameObject);
        }
        this.child = Instantiate(this.objectPrefabsDict[objectName]).GetComponent<Transform>();
        this.child.parent = this.GetComponent<Transform>();
        this.child.localPosition = new Vector3(0f, PlayerController.objectOffset, 0f);
        this.currentlyHolding = objectName;
        this.audioSource.PlayOneShot(this.pickupSound);
    }

    public void placementRequestResponse(bool accepted) {
        if (accepted) {
            this.currentlyHolding = null;
            Destroy(this.child.gameObject);
            this.audioSource.PlayOneShot(this.putDownSound);
        }
        this.tryingToPlace = false;
    }
}

public enum Objects {
    BigKnife,
    SmallKnife,
    BigFork,
    SmallFork,
    Plate,
    Napkin,
    Glass
}