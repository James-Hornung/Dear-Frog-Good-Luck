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
    [SerializeField] private InputActionReference move;
    [SerializeField] private GameObject tutorialDialogue;
    [SerializeField] private GameObject finalTutorialDialogue;
    [SerializeField] private AudioClip pickupSound;
    [SerializeField] private AudioClip putDownSound;
    [SerializeField] private List<PrefabNamePair> objectPrefabs;
    private Dictionary<Objects, GameObject> objectPrefabsDict;

    private GameManager gameManager;

    private Rigidbody2D rBody;
    private AudioSource audioSource;
    
    private Objects? currentlyHolding;
    private Transform child;
    private bool tryingToPlace;

    private InputAction interact;
    
    private Vector2 direction;

    private static float objectOffset = 0.75f;

    private bool tutorialDialogueDone;

    void Awake() {
        this.gameManager = FindObjectOfType<GameManager>();

        this.rBody = this.GetComponent<Rigidbody2D>();
        this.audioSource = this.GetComponent<AudioSource>();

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
        }
    }

    // Update is called once per frame
    void Update()
    {
        this.direction = move.action.ReadValue<Vector2>();

        if (!this.tutorialDialogueDone && this.finalTutorialDialogue == null) {
            this.tutorialDialogueDone = true;
            this.gameManager.startHawkTimer();
        }
    }

    void FixedUpdate()
    {
        if (this.tutorialDialogueDone) {
            this.rBody.MovePosition(this.rBody.position + this.direction * this.speed * Time.fixedDeltaTime);
            if (this.direction.magnitude != 0) {
                this.rBody.SetRotation(Mathf.Atan2(this.direction.y, this.direction.x) * Mathf.Rad2Deg - 90f);
            }
        }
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