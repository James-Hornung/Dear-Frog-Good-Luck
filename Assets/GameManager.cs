using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Time Till Hawk")]
    [SerializeField] private float startingTime = 180f;
    [SerializeField] private float defaultTimerSpeed = 1f;
    [SerializeField] private bool pauseWhenNotInChore = true;
    [SerializeField] private float timerSpeedMultiplier = 1f;
    [SerializeField] string worldSceneName = "Main World";
    [SerializeField] public bool frog = false;
    [SerializeField] private GameObject clipboardPanel;
    public List<TaskItem> tasks = new List<TaskItem>();
    public float remainingTime;
    private bool isTimerRunning = false;


    // UI hooks
    public event Action<float> OnTimeChanged;
    public event Action OnTimeExpired;

    //mini game scores/states

    private string currentScene;
    private List<string> choresVisited;

    //memory game
    private Vector2 correctVsIncorrectInvitations;

    //tablelaying game
    private Dictionary<int, int> placematStates;

    //sorting game
    private Dictionary<string, Vector3> pictureCoords;
    private Dictionary<string, Vector3> correctCoords; // Gets set during the first awake of the sorting game. Score is calculated by comparing with the coordinates of the pictureCoords dict, disgusting I know

    //chopping game
    private int chops;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        remainingTime = startingTime;

        this.choresVisited = new List<string>();
        this.currentScene = this.worldSceneName;

        this.placematStates = new Dictionary<int, int>();

        this.pictureCoords = new Dictionary<string, Vector3>();
        this.correctCoords = new Dictionary<string, Vector3>();

        this.chops = 0;

        if (!frog) clipboardPanel.SetActive(false);
    }

    public void Update()
    {
        // Debug.Log(this.chops);
        if (!isTimerRunning || remainingTime <= 0f)
        {
            return;
        }

        float delta  = Time.deltaTime * timerSpeedMultiplier;
        remainingTime = Mathf.Max(0f, remainingTime-delta);
        OnTimeChanged?.Invoke(remainingTime);

        if (remainingTime <= 0f)
        {
            isTimerRunning = false;
            OnTimeExpired?.Invoke();
        }
    }

    public bool choreVisited(string choreSceneName) {
        foreach (string chore in this.choresVisited) {
            if (choreSceneName == chore) {
                return true;
            }
        }

        return false;
    }

    public bool isThisChoresFirstVisit() {
        return !this.choreVisited(this.currentScene);
    }

    // chore information methods

    //memory game
    public void setMemoryGameScore(Vector2 correctVsIncorrect) {
        this.correctVsIncorrectInvitations = correctVsIncorrect;
    }

    //tablelaying game
    public int getPlacematState(int placematID) {
        if (this.placematStates.ContainsKey(placematID)) {
            return this.placematStates[placematID];
        } else {
            return -1;
        }
    }

    public void setPlacematState(Vector2 idAndState) {
        int id = (int) idAndState.x;
        int state = (int) idAndState.y;

        this.placematStates[id] = state;
    }

    //sorting game
    public Vector3 getPictureCoords(string pictureName) {
        if (this.pictureCoords.ContainsKey(pictureName)) {
            return this.pictureCoords[pictureName];
        } else {
            return new Vector3(-1, -1, -1);
        }
    }

    public void setPictureCoords(string pictureName, Vector3 coords) {
        this.pictureCoords[pictureName] = coords;
    }

    public void setCorrectPicureCoords(string pictureName, Vector3 coords) {
        if (!this.correctCoords.ContainsKey(pictureName)) { // Called every sorting game awake so only do once (at very start before the shuffle)
            this.correctCoords[pictureName] = coords;
        }
    }

    private int calculatePictureSortingScore() {
        int score = 0;
        foreach (string pictureName in this.pictureCoords.Keys) {
            Debug.Log(pictureName);
            if (this.pictureCoords[pictureName] == this.correctCoords[pictureName]) {
                score++;
            }
        }

        return score;
    }

    //chopping game

    public void logChops(int _chops) {
        this.chops += _chops;
    }

    // ===== end =====

    public void SetTimerSpeed(float multiplier)
    {
        timerSpeedMultiplier = multiplier;
    }
    public void ResetTimerSpeed()
    {
        timerSpeedMultiplier = defaultTimerSpeed;
    }
    public void EnterChore(string choreSceneName)
    {
        isTimerRunning = true;
        this.currentScene = choreSceneName;
        SceneManager.LoadScene(choreSceneName);
    }

    public void ExitChoreToWorld()
    {
        isTimerRunning = false;
        ResetTimerSpeed();
        if (!this.choreVisited(this.currentScene)) {
            this.choresVisited.Add(this.currentScene);
        }
        this.currentScene = this.worldSceneName;
        SceneManager.LoadScene(worldSceneName);
    }

    public void RecieveClipboardTasks(List<TaskItem> tasks)
    {
        this.tasks = tasks;
        // trigger ending here.
    }
}
