using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChoppedPieceController : MonoBehaviour
{
    [SerializeField] private Transform maskTransform;

    private Rigidbody2D rb2D;

    void Awake()
    {
        this.rb2D = this.GetComponent<Rigidbody2D>();
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (this.rb2D.position.y < -10f) {
            Destroy(this.gameObject);
        }
    }

    public void setScale(Vector3 scale) {
        this.GetComponent<RectTransform>().localScale = scale;
    }

    public void setSprite(Sprite sprite) {
        this.GetComponent<SpriteRenderer>().sprite = sprite;
    }

    public void setColor(Color color) { // might be temporary until vegetable sprites are made
        this.GetComponent<SpriteRenderer>().color = color;
    }

    public void positionMaskandFall(Vector2 cuts) {
        float cutStart = cuts.x;
        float cutEnd = cuts.y;
        float middle = (cutEnd - cutStart) / 2 + cutStart;
        float diff = cutEnd - cutStart;
        this.maskTransform.localPosition = new Vector3(0f, middle, 0f);
        this.maskTransform.localScale = new Vector3(diff, 1f, 1f);

        this.rb2D.gravityScale = 1;
        this.rb2D.AddForce(new Vector2(-5f, 1f), ForceMode2D.Impulse);
    }
}
