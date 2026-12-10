using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PictureShuffler : MonoBehaviour
{
    [SerializeField] private GameObject tutorialDialogue;
    [SerializeField] private GameObject finalTutorialDialogue;
    [SerializeField] private List<RectTransform> pictures;

    private GameManager gameManager;

    private bool tutorialDialogueDone;

    void Awake()
    {
        this.gameManager = FindObjectOfType<GameManager>();
        this.tutorialDialogueDone = false;
    }

    // Start is called before the first frame update
    void Start()
    {
        if (this.gameManager.isThisChoresFirstVisit()) {
            this.shuffle();
            this.tutorialDialogue.SendMessage("go");
        } else {
            Destroy(this.finalTutorialDialogue);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!this.tutorialDialogueDone && this.finalTutorialDialogue == null) {
            this.tutorialDialogueDone = true;
            this.gameManager.startHawkTimer();
        }
    }

    private void shuffle() {
        int index1, index2;
        for (int i = 0; i < 100; i++) {
            index1 = Random.Range(0, this.pictures.Count);
            index2 = Random.Range(0, this.pictures.Count);
            this.swap(index1, index2);
        }
    }

    private void swap(int index1, int index2) {
        RectTransform picture1 = this.pictures[index1];
        RectTransform picture2 = this.pictures[index2];

        Vector2 pos1 = picture1.anchoredPosition;
        picture1.anchoredPosition = picture2.anchoredPosition;
        picture2.anchoredPosition = pos1;
    }
}
