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
        if (this.gameManager.isFrog()) {
            if (this._choreSceneName == "Sorting Game") {
                gameManager.EnterChore(_choreSceneName);
            }
        } else {
            if (this.singleTimeChore) {
                if (!this.gameManager.choreVisited(this._choreSceneName)) {
                    this.gameManager.EnterChore(this._choreSceneName);
                }
            } else {
                this.gameManager.EnterChore(this._choreSceneName);
            }
        }
    }

    public string getInteractionText() {
        if (this.gameManager.isFrog()) {
            if (this._choreSceneName == "Sorting Game") {
                return _interactionText;
            } else {
                return "";
            }
        } else {
            if (this.singleTimeChore) {
                if (!this.gameManager.choreVisited(this._choreSceneName)) {
                    return _interactionText;
                } else {
                    return "";
                }
            } else {
                return _interactionText;
            }
        }
    }
}
