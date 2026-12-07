using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PictureController : MonoBehaviour, IPointerClickHandler
{

    [SerializeField] private GameObject text;

    private static PictureController firstSelected;
    private static PictureController currentlyShowingText;

    private RectTransform rectTrans;

    private GameManager gameManager;

    void Awake() {
        this.rectTrans = this.GetComponent<RectTransform>();
        this.gameManager = FindObjectOfType<GameManager>();

        this.gameManager.setCorrectPicureCoords(this.gameObject.name, this.rectTrans.position);

        Vector3 newPos = this.gameManager.getPictureCoords(this.gameObject.name);
        if (newPos != new Vector3(-1, -1, -1)) {
            this.rectTrans.position = newPos;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        this.text.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnDestroy() 
    {
        this.gameManager.setPictureCoords(this.gameObject.name, this.rectTrans.position);
    }

    public void OnClicked() {
        if (firstSelected == null) {
            firstSelected = this;
            this.GetComponent<Image>().color = Color.red; // TODO: Replace with a border or something
            return;
        }

        PictureController first = firstSelected;
        firstSelected = null;
        first.GetComponent<Image>().color = Color.white; // border here too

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
                currentlyShowingText.text.SetActive(false);
            }
            currentlyShowingText = this;
            currentlyShowingText.text.SetActive(true);
        }
    }
}
