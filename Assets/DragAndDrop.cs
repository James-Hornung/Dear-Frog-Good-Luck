using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DragAndDrop : MonoBehaviour
{
    [Header("Drag n' Drop Settings")]
    [SerializeField] public bool dragable = false;
    [SerializeField] private float uprightSpeed = 360f;
    Vector3 mousePosition;
    Coroutine uprightRoutine;

    [SerializeField] Camera mainCamera;
    void Awake()
    {
       mainCamera = GameObject.Find("Main Camera").GetComponent<Camera>();
    }
    private Vector3 GetMousePos()
    {
        return mainCamera.WorldToScreenPoint(transform.position);
    }

    private void OnMouseDown()
    {
        // this.GetComponent<BoxCollider2D>().enabled = false;
        if (uprightRoutine != null)
        {
            StopCoroutine(uprightRoutine);
        }
        uprightRoutine = StartCoroutine(RotateUpright());
        mousePosition = Input.mousePosition - GetMousePos();
    }

    private IEnumerator RotateUpright()
    {
        while (Quaternion.Angle(transform.rotation, Quaternion.identity) > 0.01f)
        {
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                Quaternion.identity,
                uprightSpeed * Time.deltaTime
            );
            yield return null;
        }
        transform.rotation = Quaternion.identity;
        uprightRoutine = null;
    }
    // private void OnMouseUp()
    // {
    //     this.GetComponent<BoxCollider2D>().enabled = true;
    // }

    private void OnMouseDrag()
    {
        if (dragable != false) transform.position = mainCamera.ScreenToWorldPoint(Input.mousePosition - mousePosition);
    }
}
