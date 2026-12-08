using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class KnifeController : MonoBehaviour
{
    [SerializeField] private List<GameObject> vegetables;

    private GameObject currentVegetable;
    private int vegetableIndex;

    private const float maxX = 1.74f; // maximum world space coordinates that I want the line to go to (end of vegetable)
    private const float minX = -3.45f; // front of vegetable;
    private const float endOfVegetableMargin = 0.07f;

    private const float cutCooldown = 1;

    private float finalCutTime;


    private Transform myTransform; 

    private float lastCutX;

    // Start is called before the first frame update
    void Start()
    {
        this.myTransform = this.GetComponent<Transform>();
        this.vegetableIndex = 0;
        this.currentVegetable = this.vegetables[this.vegetableIndex];
        this.currentVegetable.SetActive(true);
        this.lastCutX = KnifeController.minX;
        this.finalCutTime = Time.time - KnifeController.cutCooldown;
    }

    // Update is called once per frame
    void Update()
    {
        this.updatePosition();

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && Time.time > this.finalCutTime + KnifeController.cutCooldown) {
            Vector2 clickPosition = this.GetMouseWorldPosition();
            if (this.lastCutX < clickPosition.x && clickPosition.x <= KnifeController.maxX) {
                float cutPos = Mathf.InverseLerp(KnifeController.minX, KnifeController.maxX, clickPosition.x);
                this.currentVegetable.SendMessage("cutAt", cutPos);
                this.lastCutX = clickPosition.x;

                if (KnifeController.maxX - this.lastCutX < KnifeController.endOfVegetableMargin) {
                    this.nextVegetable();
                }
            }
        }
    }

    private void updatePosition() {
        float newX = Mathf.Clamp(this.GetMouseWorldPosition().x, this.lastCutX, KnifeController.maxX);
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
            this.lastCutX = KnifeController.minX;
            this.finalCutTime = Time.time;
        } else {
            GameManager gameManager = FindObjectOfType<GameManager>();
            gameManager.ExitChoreToWorld();
        }
    }
}
