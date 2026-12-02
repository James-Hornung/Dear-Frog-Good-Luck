using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChoreInteractable : MonoBehaviour, IInteractable
{
    [Header("Interaction Variables")]
    [SerializeField] private string _interactionText = "[E] to interact";
    [SerializeField] private string _choreSceneName = "MainWorld";
    public string InteractionText => _interactionText;

    public void Interact()
    {
        SceneManager.LoadScene(_choreSceneName);
    }
}
