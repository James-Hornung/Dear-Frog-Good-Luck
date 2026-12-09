using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class DialogueController : MonoBehaviour
{

    [SerializeField] private bool onStart;
    [SerializeField] private float timeToComplete;
    [SerializeField] private string message;
    [SerializeField] private GameObject followUpDiaglogue;

    [SerializeField] private TMP_Text textField;
    [SerializeField] private TMP_Text buttonPressPrompt;

    private static float timeOfLastInput;
    private const float inputCooldown = 0.5f;

    private Canvas canvas;
    
    private bool begun;
    private bool speaking;
    private float timeOfLastChar;
    private float timePerChar;
    private int i;

    void Awake()
    {
        this.begun = false;
        this.speaking = false;
        this.i = 0;

        this.buttonPressPrompt.text = "Press any button to skip";

        this.canvas = this.GetComponent<Canvas>();
        this.canvas.enabled = false;
    }

    // Start is called before the first frame update
    void Start()
    {
        timeOfLastInput = Time.time;
        if (this.onStart) {
            this.go(this.message);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(this.begun) {
            if (this.i < this.message.Length && this.timeOfLastChar + this.timePerChar < Time.time) {
                this.textField.text += this.message[this.i];
                this.i++;
                this.timeOfLastChar = Time.time;
                if (this.i == this.message.Length) {
                    this.buttonPressPrompt.text = "Press any button to continue";
                }
            }

            if ((Keyboard.current?.anyKey.wasPressedThisFrame == true || Mouse.current?.leftButton.wasPressedThisFrame == true) && Time.time > timeOfLastInput + DialogueController.inputCooldown) {
                timeOfLastInput = Time.time;
                if (this.i < this.message.Length) {
                    this.textField.text = this.message;
                    this.i = this.message.Length;
                    this.buttonPressPrompt.text = "Press any button to continue";
                } else {
                    if (this.followUpDiaglogue != null) {
                        this.followUpDiaglogue.SendMessage("go");
                    }
                    Destroy(this.gameObject);
                }
            }
        }
    }

    public void go() {
        this.go(this.message);
    }

    public void go(string message) {
        this.canvas.enabled = true;
        this.message = message;
        this.begun = true;
        this.speaking = true;
        this.textField.text = "" + this.message[this.i];
        this.i++;
        this.timeOfLastChar = Time.time;
        this.timePerChar =  this.timeToComplete / this.message.Length;
    }
}
