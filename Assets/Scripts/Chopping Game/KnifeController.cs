using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class KnifeController : MonoBehaviour
{
    [SerializeField] private GameObject tutorialDialogue;
    [SerializeField] private GameObject finalTutorialDialogue; // will become null when dialogue is done
    [SerializeField] private List<GameObject> vegetables;
    [SerializeField] private AudioClip chopSound;

    private GameObject currentVegetable;
    private int vegetableIndex;

    private float[] maxXs = {5.42f, 3.35f}; // maximum world space coordinates that I want the line to go to (end of vegetable)
    private float[] minXs = {-6.75f, -3.44f}; // front of vegetable;
    private Vector3[] scales = {new Vector3(0.03f, 3f, 1f), new Vector3(0.03f, 8f, 1f)};
    private float currentMaxX;
    private float currentMinX;
    private bool currentlyCarrot;
    private const float endOfVegetableMargin = 0.07f;

    private const float cutCooldown = 1;

    private float finalCutTime;

    private GameManager gameManager;

    private Transform myTransform;
    private AudioSource audioSource;
    
    private float lastCutX;

    private bool tutorialDialogueDone = false;

    void Awake()
    {
        this.gameManager = FindObjectOfType<GameManager>();
        this.myTransform = this.GetComponent<Transform>();
        this.audioSource = this.GetComponent<AudioSource>();
    }

    // Start is called before the first frame update
    void Start()
    {
        this.vegetableIndex = 0;
        this.currentVegetable = this.vegetables[this.vegetableIndex];
        this.currentVegetable.SetActive(true);
        this.currentlyCarrot = true;
        this.currentMaxX = this.maxXs[0];
        this.currentMinX = this.minXs[0];
        this.myTransform.localScale = this.scales[0];
        this.lastCutX = this.currentMinX;
        this.finalCutTime = Time.time - KnifeController.cutCooldown;
    }

    // Update is called once per frame
    void Update()
    {
        if (!this.tutorialDialogueDone && this.finalTutorialDialogue == null) {
            this.tutorialDialogueDone = true;
            this.gameManager.startHawkTimer();
        }

        this.updatePosition();

        if (this.tutorialDialogueDone && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && Time.time > this.finalCutTime + KnifeController.cutCooldown) {
            Vector2 clickPosition = this.GetMouseWorldPosition();
            if (this.lastCutX < clickPosition.x && clickPosition.x <= this.currentMaxX) {
                float cutPos = Mathf.InverseLerp(this.currentMinX, this.currentMaxX, clickPosition.x);
                this.currentVegetable.SendMessage("cutAt", cutPos);
                this.lastCutX = clickPosition.x;

                this.audioSource.pitch = Random.Range(0.9f, 1.1f);
                this.audioSource.PlayOneShot(this.chopSound);

                if (this.currentMaxX - this.lastCutX < KnifeController.endOfVegetableMargin) {
                    this.nextVegetable();
                }
            }
        }
    }

    private void updatePosition() {
        float newX = Mathf.Clamp(this.GetMouseWorldPosition().x, this.lastCutX, this.currentMaxX);
        this.myTransform.position = new Vector3(newX, 0f, 0f);
    }

    private Vector2 GetMouseWorldPosition() {
        Camera cam = Camera.main;
        Vector2 screenPos = Mouse.current.position.ReadValue();

        // Distance from the camera to the gameplay plane at world Z = 0.
        float depth = 0f - cam.transform.position.z;

        return cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, depth));
    }

    private void nextVegetable() {
        this.currentVegetable.SetActive(false);
        if (++this.vegetableIndex < this.vegetables.Count) {
            this.currentVegetable = this.vegetables[this.vegetableIndex];
            this.currentVegetable.SetActive(true);
            this.currentlyCarrot = !this.currentlyCarrot;
            if (this.currentlyCarrot) {
                this.currentMaxX = this.maxXs[0];
                this.currentMinX = this.minXs[0];
                this.myTransform.localScale = this.scales[0];
            } else {
                this.currentMaxX = this.maxXs[1];
                this.currentMinX = this.minXs[1];
                this.myTransform.localScale = this.scales[1];
            }
            this.lastCutX = this.currentMinX;
            this.finalCutTime = Time.time;
        } else {
            GameManager gameManager = FindObjectOfType<GameManager>();
            gameManager.ExitChoreToWorld();
        }
    }
}
