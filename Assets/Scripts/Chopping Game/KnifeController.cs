using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class KnifeController : MonoBehaviour
{
    [SerializeField] private GameObject carrot;

    private const float maxX = 1.74f; // maximum world space coordinates that I want the line to go to (end of carrot)
    private const float minX = -3.45f; // front of carrot

    private Transform myTransform; 

    private float lastCutX;

    // Start is called before the first frame update
    void Start()
    {
        this.myTransform = this.GetComponent<Transform>();
        this.lastCutX = KnifeController.minX;
    }

    // Update is called once per frame
    void Update()
    {
        this.updatePosition();

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) {
            Vector2 clickPosition = this.GetMouseWorldPosition();
            if (this.lastCutX < clickPosition.x && clickPosition.x <= KnifeController.maxX) {
                float cutPos = Mathf.InverseLerp(KnifeController.minX, KnifeController.maxX, clickPosition.x);
                this.carrot.SendMessage("cutAt", cutPos);
                this.lastCutX = clickPosition.x;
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
}
