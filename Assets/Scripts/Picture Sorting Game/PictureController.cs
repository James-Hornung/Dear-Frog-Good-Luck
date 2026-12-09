using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PictureController : MonoBehaviour, IPointerClickHandler
{

    [SerializeField] private GameObject text;
    [SerializeField] private Sprite front;
    [SerializeField] private Sprite back;

    private static PictureController firstSelected;
    private static PictureController currentlyShowingText;

    private Vector3 selectedScale = new Vector3(3f, 3f, 3f);
    private Vector3 normalScale;

    private RectTransform rectTrans;
    private Image image;

    private GameManager gameManager;

    void Awake() {
        this.rectTrans = this.GetComponent<RectTransform>();
        this.image = this.GetComponent<Image>();

        this.gameManager = FindObjectOfType<GameManager>();

        this.normalScale = this.rectTrans.localScale;

        this.gameManager.setCorrectPicureCoords(this.gameObject.name, this.rectTrans.anchoredPosition);

        Vector3 newPos = this.gameManager.getPictureCoords(this.gameObject.name);
        if (newPos != new Vector3(-1, -1, -1)) {
            this.rectTrans.anchoredPosition = newPos;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        this.showFront();
    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnDestroy()
    {
        this.gameManager.setPictureCoords(this.gameObject.name, this.rectTrans.anchoredPosition);
    }

    public void OnClicked() {
        if (firstSelected == null) {
            firstSelected = this;
            this.rectTrans.localScale = this.selectedScale;
            return;
        }

        PictureController first = firstSelected;
        firstSelected = null;
        first.rectTrans.localScale = first.normalScale;

        if (first == this) return; // Same button clicked -> cancel selection

        Vector2 firstPosition = first.rectTrans.anchoredPosition;
        first.rectTrans.anchoredPosition = this.rectTrans.anchoredPosition;
        this.rectTrans.anchoredPosition = firstPosition;
    }

    // On Right Click
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            if (currentlyShowingText != null) {
                currentlyShowingText.showFront();
            }
            if (currentlyShowingText != this) {
                currentlyShowingText = this;
                currentlyShowingText.showBack();
            } else {
                currentlyShowingText = null;
            }
        }
    }

    public void showFront() {
        this.text.SetActive(false);
        this.image.sprite = this.front;
    }

    public void showBack() {
        this.text.SetActive(true);
        this.image.sprite = this.back;
    }
}
