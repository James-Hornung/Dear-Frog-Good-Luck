using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PaperHide : MonoBehaviour
{
    [SerializeField] List<GameObject> papers;

    private GameManager gameManager;

    void Awake() {
        this.gameManager = FindObjectOfType<GameManager>();
    }

    // Start is called before the first frame update
    void Start()
    {
        foreach(GameObject paper in this.papers) {
            paper.SetActive(!this.gameManager.choreVisited("Memory Game"));
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
