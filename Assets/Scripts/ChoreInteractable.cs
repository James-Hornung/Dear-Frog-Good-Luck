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
    private GameManager gameManager;
    public void Awake()
    {
        gameManager = FindObjectOfType<GameManager>();
    }
    public void Interact()
    {
        gameManager.EnterChore(_choreSceneName);
    }
}
