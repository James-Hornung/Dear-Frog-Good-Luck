using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VegetableShow : MonoBehaviour
{

    [SerializeField] private Sprite beforeSprite;
    [SerializeField] private Sprite afterSprite;
    [SerializeField] private SpriteRenderer table;

    private GameManager gameManager;

    void Awake()
    {
        this.gameManager = FindObjectOfType<GameManager>();
    }

    // Start is called before the first frame update
    void Start()
    {
        if (this.gameManager.choreVisited("Chopping Game")) {
            this.table.sprite = this.afterSprite;
        } else {
            this.table.sprite = this.beforeSprite;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
