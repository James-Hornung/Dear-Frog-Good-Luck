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

    //sorting game
    private Dictionary<int, int> placematStates;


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
    }

    public void Update()
    {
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

    private bool choreVisited(string choreSceneName) {
        foreach (string chore in this.choresVisited) {
            if (choreSceneName == chore) {
                return true;
            }
        }

        return false;
    }

    // chore information methods

    public void setMemoryGameScore(Vector2 correctVsIncorrect) {
        this.correctVsIncorrectInvitations = correctVsIncorrect;
    }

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

    // ===== end =====

    public void SetTimerSpeed(float multiplier)
    {
        timerSpeedMultiplier = multiplier;
    }
    public void ResetTimerSpeed()
    {
        timerSpeedMultiplier = 1f;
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
        if (this.choreVisited(this.currentScene)) {
            this.choresVisited.Add(this.currentScene);
        }
        this.currentScene = this.worldSceneName;
        SceneManager.LoadScene(worldSceneName);
    }
}
