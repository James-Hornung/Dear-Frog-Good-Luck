using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BadMouseEnding : Ending
{
    [SerializeField] GameObject finalDialogueOfFirstInteraction;
    [SerializeField] GameObject secondDialogue;
    [SerializeField] GameObject mouse;

    private GameManager gameManager;

    private Rigidbody2D rb2D;

    private Vector2 endOfWalk = new Vector2(-1.7f, -1f);
    private float timeToWalk = .25f;

    private int stage;

    private float timeOfStageTransition;

    void Awake()
    {
        this.gameManager = FindObjectOfType<GameManager>();

        this.rb2D = this.GetComponent<Rigidbody2D>();

        this.stage = 0;
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        switch (stage) {
            case 0: // first dialogue sequence
                if (this.finalDialogueOfFirstInteraction == null) {
                    this.stage++;
                    this.timeOfStageTransition = Time.time;
                }
                break;
            
            case 1: //walk over to mouse
                if (!this.enoughTimeElapsed(1f)) break;

                if (Vector2.Distance(this.rb2D.position, this.endOfWalk) > 0.05f) {
                    Vector2 dir = this.endOfWalk - this.rb2D.position;
                    this.rb2D.MovePosition(this.rb2D.position + (dir.normalized / this.timeToWalk) * Time.deltaTime);
                } else {
                    this.stage++;
                    this.timeOfStageTransition = Time.time;
                }
                break;
            
            case 2: // eat mouse
                if (!this.enoughTimeElapsed(1f)) break;

                Destroy(this.mouse);

                // play eat sound?
                // spawn blood?
                this.stage++;
                this.timeOfStageTransition = Time.time;
                break;
            
            case 3: // turn to talk to frog
                if (!this.enoughTimeElapsed(1f)) break;

                this.GetComponent<SpriteRenderer>().flipX = true;

                this.stage++;
                this.timeOfStageTransition = Time.time;
                break;
            
            case 4:
                if (!this.enoughTimeElapsed(0.1f)) break;

                this.secondDialogue.SendMessage("go");
                this.stage++;
                break;
            
            case 5:
                if (this.finalDialogue == null) {
                    if (this.gameManager.isPukeEnding()) {
                        SceneManager.LoadScene("Bad Mouse-Puke");
                    } else {
                        SceneManager.LoadScene("Stats");
                    }
                }
                break;
        }
    }

    private bool enoughTimeElapsed(float pauseLength) {
        return Time.time > this.timeOfStageTransition + pauseLength;
    }
}
