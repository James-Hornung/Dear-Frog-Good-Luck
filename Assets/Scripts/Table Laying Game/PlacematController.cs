using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlacematController : MonoBehaviour
{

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

    private int state = 0;

    private GameObject player;

    // Start is called before the first frame update
    void Start()
    {
        this.player = GameObject.Find("Player");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void updateSprite() {
        // this will need implementing when we have the sprites.
        // for now I change the colour through the rainbow depending on how many items have been placed
        Color[] colors = {Color.black, Color.red, Color.yellow, Color.green, Color.cyan, Color.blue, Color.magenta, Color.white};
        int count = 0;
        foreach (int mask in PlacematController.objectMaskLookup.Values) {
            if ((this.state & mask) != 0) {
                count++;
            }
        }
        this.GetComponent<SpriteRenderer>().color = colors[count];
    }

    public void placementRequest(Objects? objectName) {
        if (objectName == null) {return;}
        bool itemAlreadyPlaced = (this.state & PlacematController.objectMaskLookup[objectName]) != 0;
        this.player.SendMessage("placementRequestResponse", !itemAlreadyPlaced);
        
        this.state |= PlacematController.objectMaskLookup[objectName];

        this.updateSprite();
    }
}
