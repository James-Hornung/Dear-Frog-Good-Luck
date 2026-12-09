using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Ending : MonoBehaviour
{
    [SerializeField] protected GameObject finalDialogue;

    protected GameManager gameManager;

    void Awake()
    {
        this.gameManager = FindObjectOfType<GameManager>();
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (finalDialogue == null) {
            //this.gameManager.startStatistics();
        }
    }
}
