using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChoreInteractable : MonoBehaviour, IInteractable
{
    [Header("Interaction Variables")]
    [SerializeField] private string _interactionText = "[E] to interact";

    public string InteractionText => _interactionText;

    public void Interact()
    {
        Debug.Log("Interacted with Chore");
    }
}
