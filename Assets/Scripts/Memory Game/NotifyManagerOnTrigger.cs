using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class NotifyManagerOnTrigger : MonoBehaviour
{
    [Header("Collision To Be Detected")]
    [SerializeField] public string objectTag;
    public event Action<NotifyManagerOnTrigger, Collider2D> OnTriggered;
    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("This happened");
        if (!string.IsNullOrEmpty(objectTag) && !other.CompareTag(objectTag))
            return;

        OnTriggered?.Invoke(this, other);
    }
}
