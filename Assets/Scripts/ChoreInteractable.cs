using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChoreInteractable : MonoBehaviour, IInteractable
{
    [Header("Interaction Variables")]
    [SerializeField] private string _interactionText = "[E] to interact";
    [SerializeField] private string _choreSceneName = "MainWorld";
    [SerializeField] private bool singleTimeChore;
    private GameManager gameManager;
    public void Awake()
    {
        gameManager = FindObjectOfType<GameManager>();
    }
    public void Interact()
    {
        if (!(singleTimeChore && gameManager.choreVisited(_choreSceneName))) {
            gameManager.EnterChore(_choreSceneName);
        }
    }

    public string getInteractionText() {
        if (singleTimeChore && gameManager.choreVisited(_choreSceneName)) {
            return "";
        } else {
            return _interactionText;
        }
    }
}
