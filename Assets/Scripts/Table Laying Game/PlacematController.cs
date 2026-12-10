using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlacematController : MonoBehaviour
{
    [SerializeField] private int id;
    [SerializeField] private bool inMinigame;

    [Header("Masks")]
    [SerializeField] private GameObject plateSpriteMask;
    [SerializeField] private GameObject bigForkSpriteMask;
    [SerializeField] private GameObject bigKnifeSpriteMask;
    [SerializeField] private GameObject smallForkSpriteMask;
    [SerializeField] private GameObject smallKnifeSpriteMask;
    [SerializeField] private GameObject napkinSpriteMask;
    [SerializeField] private GameObject glassSpriteMask;

    private static Dictionary<Objects?, int> objectMaskLookup =  new Dictionary<Objects?, int>
    {
        { Objects.BigKnife, 1 },
        { Objects.SmallKnife, 2 },
        { Objects.BigFork, 4 },
        { Objects.SmallFork, 8 },
        { Objects.Plate, 16 },
        { Objects.Napkin, 32 },
        { Objects.Glass, 64 }
    };

    private Dictionary<int, GameObject> spriteMaskLookup;

    private int state = 0;

    private GameObject player;
    private GameManager gameManager;

    void Awake()
    {        
        this.gameManager = FindObjectOfType<GameManager>();

        this.spriteMaskLookup = new Dictionary<int, GameObject>()
        {
            {PlacematController.objectMaskLookup[Objects.Plate], this.plateSpriteMask},
            {PlacematController.objectMaskLookup[Objects.BigFork], this.bigForkSpriteMask},
            {PlacematController.objectMaskLookup[Objects.BigKnife], this.bigKnifeSpriteMask},
            {PlacematController.objectMaskLookup[Objects.SmallFork], this.smallForkSpriteMask},
            {PlacematController.objectMaskLookup[Objects.SmallKnife], this.smallKnifeSpriteMask},
            {PlacematController.objectMaskLookup[Objects.Napkin], this.napkinSpriteMask},
            {PlacematController.objectMaskLookup[Objects.Glass], this.glassSpriteMask}
        };
    }

    // Start is called before the first frame update
    void Start()
    {
        int savedState = this.gameManager.getPlacematState(this.id);
        if (savedState != -1) {
            this.state = savedState;
            this.updateSprite();
        }
        if (this.inMinigame) {
            this.player = GameObject.Find("Player");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnDestroy() {
        if (this.inMinigame) {
            this.gameManager.setPlacematState(new Vector2(this.id, this.state));
        }
    }

    private void updateSprite() {
        // this will need implementing when we have the sprites.
        // for now I change the colour through the rainbow depending on how many items have been placed
        foreach (int i in PlacematController.objectMaskLookup.Values) {
            this.spriteMaskLookup[i].SetActive((this.state & i) != 0);
        }
    }

    public void placementRequest(Objects? objectName) {
        if (objectName == null) {return;}
        bool itemAlreadyPlaced = (this.state & PlacematController.objectMaskLookup[objectName]) != 0;
        this.player.SendMessage("placementRequestResponse", !itemAlreadyPlaced);
        
        this.state |= PlacematController.objectMaskLookup[objectName];

        this.updateSprite();
    }
}
