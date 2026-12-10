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
    [SerializeField] private AudioClip swapSound;
    [SerializeField] private AudioClip flipSound;
    [SerializeField] private GameObject startDialogue;
    [SerializeField] private GameObject lastDialogue;

    private AudioSource audioSource;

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
        this.audioSource = this.GetComponent<AudioSource>();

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
        if (this.gameManager.isFrog()) {
            Destroy(this.startDialogue);
        }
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
        if (this.lastDialogue != null || this.gameManager.isFrog()) return;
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

        this.audioSource.PlayOneShot(this.swapSound);
    }

    // On Right Click
    public void OnPointerClick(PointerEventData eventData)
    {
        if (this.lastDialogue != null || this.gameManager.isFrog()) return;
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
            this.audioSource.pitch = Random.Range(0.9f, 1.1f);
            this.audioSource.PlayOneShot(this.flipSound);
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
