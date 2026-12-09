using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChoppedPieceController : MonoBehaviour
{
    [SerializeField] private Transform maskTransform;

    private RectTransform rectTrans;
    private Rigidbody2D rb2D;

    void Awake()
    {
        this.rectTrans = this.GetComponent<RectTransform>();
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

    public void setTransformValues(RectTransform source) {
        this.rectTrans.anchorMin = source.anchorMin;
        this.rectTrans.anchorMax = source.anchorMax;
        this.rectTrans.pivot = source.pivot;

        this.rectTrans.sizeDelta = source.sizeDelta;
        this.rectTrans.anchoredPosition3D = source.anchoredPosition3D;
        this.rectTrans.localRotation = source.localRotation;
        this.rectTrans.localScale = source.localScale;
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
        this.maskTransform.localPosition = new Vector3(middle, 1.6f, 0f);
        this.maskTransform.localScale = new Vector3(100f, diff, 1f);

        this.rb2D.gravityScale = 1;
        this.rb2D.AddForce(new Vector2(-5f, 1f), ForceMode2D.Impulse);
    }
}
