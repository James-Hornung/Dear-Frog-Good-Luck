using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorldPicturesController : MonoBehaviour
{
    [System.Serializable]
    private struct nameSpritePair {
        public string name;
        public Sprite sprite; 
    }

    [SerializeField] private List<nameSpritePair> namesAndSprite;
    [SerializeField] private SpriteRenderer leftPortrait;
    [SerializeField] private SpriteRenderer middlePortrait;
    [SerializeField] private SpriteRenderer rightPortrait;
    
    private Dictionary<string, Sprite> sprites;

    private GameManager gameManager;

    // Start is called before the first frame update
    void Start()
    {
        this.gameManager = FindObjectOfType<GameManager>();

        this.sprites = new Dictionary<string, Sprite>();
        foreach (nameSpritePair pair in namesAndSprite) {
            this.sprites[pair.name] = pair.sprite;
        }

        this.leftPortrait.sprite = this.sprites[this.gameManager.getWorldPortraitName(0)];
        this.middlePortrait.sprite = this.sprites[this.gameManager.getWorldPortraitName(1)];
        this.rightPortrait.sprite = this.sprites[this.gameManager.getWorldPortraitName(2)];
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
