using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BadFrogPardonEnding : Ending
{
    [SerializeField] GameObject finalDialogueOfFirstInteraction;
    [SerializeField] GameObject thinkingDialogue;
    [SerializeField] GameObject endOfThinkingDialogue;
    [SerializeField] GameObject secondDialogue;
    [SerializeField] Rigidbody2D cameraRB2D;

    private GameManager gameManager;

    private Rigidbody2D rb2D;

    private Vector2 endOfWalk = new Vector2(-3f, 2f);
    private Vector2 endOfWalkBack;
    private float timeToWalk = 1f;

    private float cameraPanDistance = 2f;
    private float cameraPanDuration = 1f;
    private float cameraPanStartTime = -1f;
    private float cameraOffset;

    private int stage;

    private float timeOfStageTransition;

    void Awake()
    {
        this.gameManager = FindObjectOfType<GameManager>();

        this.rb2D = this.GetComponent<Rigidbody2D>();

        this.endOfWalkBack = this.rb2D.position;

        this.stage = 0;

    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        switch (stage) {
            case 0: // first dialogue sequence
                if (this.finalDialogueOfFirstInteraction == null) {
                    this.stage++;
                    this.timeOfStageTransition = Time.fixedTime;
                }
                break;
            
            case 1: //walk over to paintings
                if (!this.enoughTimeElapsed(1f)) break;

                if (Vector2.Distance(this.rb2D.position, this.endOfWalk) > 0.05f) {
                    Vector2 dir = this.endOfWalk - this.rb2D.position;
                    this.rb2D.MovePosition(this.rb2D.position + (dir.normalized / this.timeToWalk) * Time.fixedDeltaTime);
                    this.cameraRB2D.MovePosition(this.cameraRB2D.position + (dir.normalized / this.timeToWalk) * Time.fixedDeltaTime);
                } else {
                    this.stage++;
                    this.timeOfStageTransition = Time.fixedTime;
                }
                break;
            
            case 2: // pan camera up
                if (!this.enoughTimeElapsed(0f)) break;

                if (this.cameraPanStartTime == -1f) {
                    this.cameraPanStartTime = Time.fixedTime;
                }
                this.cameraRB2D.MovePosition(this.cameraRB2D.position + new Vector2(0f, this.cameraPanDistance * (Time.fixedDeltaTime / this.cameraPanDuration)));
                
                if (Time.time > this.cameraPanStartTime + this.cameraPanDuration) {
                    this.stage++;
                    this.timeOfStageTransition = Time.fixedTime;
                    this.cameraPanStartTime = -1f;
                }
                break;
            
            case 3: // start thinking dialogue sequence
                if (!this.enoughTimeElapsed(1f)) break;

                this.thinkingDialogue.SendMessage("go");

                this.stage++;
                this.timeOfStageTransition = Time.fixedTime;
                break;
            
            case 4: // end of thinking dialogue sequence
                if (!this.enoughTimeElapsed(1f)) break;

                if (this.endOfThinkingDialogue == null) {
                    this.stage++;
                    this.timeOfStageTransition = Time.fixedTime;
                }
                break;
            
            case 5:
                if (!this.enoughTimeElapsed(0.5f)) break;

                if (this.cameraPanStartTime == -1f) {
                    this.cameraPanStartTime = Time.fixedTime;
                }
                this.cameraRB2D.MovePosition(this.cameraRB2D.position - new Vector2(0f, this.cameraPanDistance * (Time.fixedDeltaTime / this.cameraPanDuration)));
                
                if (Time.time > this.cameraPanStartTime + this.cameraPanDuration) {
                    this.stage++;
                    this.timeOfStageTransition = Time.fixedTime;
                }
                break;
            
            case 6: // walk back
                if (!this.enoughTimeElapsed(0.1f)) break;

                if (Vector2.Distance(this.rb2D.position, this.endOfWalkBack) > 0.05f) {
                    Vector2 dir = this.endOfWalkBack - this.rb2D.position;
                    this.rb2D.MovePosition(this.rb2D.position + (dir.normalized / this.timeToWalk) * Time.fixedDeltaTime);
                    this.cameraRB2D.MovePosition(this.cameraRB2D.position + (dir.normalized / this.timeToWalk) * Time.fixedDeltaTime);
                } else {
                    this.stage++;
                    this.timeOfStageTransition = Time.fixedTime;
                }
                break;
            
            case 7: // last dialogue

                this.secondDialogue.SendMessage("go");
                this.stage++;
                this.timeOfStageTransition = Time.fixedTime;
                break;
            
            case 8:
                if(!this.enoughTimeElapsed(0f)) break;
                if(this.finalDialogue == null) {
                    SceneManager.LoadScene("Stats");
                }
                break;
        }
    }

    private bool enoughTimeElapsed(float pauseLength) {
        return Time.fixedTime > this.timeOfStageTransition + pauseLength;
    }
}
