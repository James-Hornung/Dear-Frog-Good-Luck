using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private EndingMaker endingMaker;

    [Header("Time Till Hawk")]
    [SerializeField] private float startingTime = 180f;
    [SerializeField] private float defaultTimerSpeed = 1f;
    [SerializeField] private bool pauseWhenNotInChore = true;
    [SerializeField] private float timerSpeedMultiplier = 1f;
    [SerializeField] string worldSceneName = "Main World";
    [SerializeField] public bool frog = false;
    [SerializeField] private GameObject clipboardPanel;
    [SerializeField] private GameObject timerUI;
    public List<TaskItem> tasks = new List<TaskItem>();
    public float remainingTime;
    private bool isTimerRunning = false;

    [SerializeField] private WorldPlayerController playerController;
    private bool lastAppliedFrogState;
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
    private int choppingScoreSum;
    private int vegetableCount;

    //game scores
    private Dictionary<string, int> choreScores;
    private bool pukeEnding = false;
    

    public bool frogDialogueHappend = false;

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

        this.endingMaker = new EndingMaker();
        this.choreScores = new Dictionary<string, int>();

        this.choresVisited = new List<string>();
        this.currentScene = this.worldSceneName;

        this.placematStates = new Dictionary<int, int>();

        this.pictureCoords = new Dictionary<string, Vector3>();
        this.correctCoords = new Dictionary<string, Vector3>();

        this.choppingScoreSum = 0;
        this.vegetableCount = 0;

        SyncPlayerSpriteSet(force: true);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        OnTimeExpired += HandleTimeExpired;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        OnTimeExpired -= HandleTimeExpired;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SyncPlayerSpriteSet(force: true);

        if (remainingTime <= 0f)
        {
            HideSceneTimerObjects();
        }
    }

    private void HandleTimeExpired()
    {
        HideSceneTimerObjects();

        if (clipboardPanel != null)
        {
            clipboardPanel.SetActive(true);
        }

        SetFrog(!frog);

        if (!string.IsNullOrEmpty(this.currentScene) && this.currentScene != this.worldSceneName)
        {
            ExitChoreToWorld();
        }
    }

    private void HideSceneTimerObjects()
    {
        if (timerUI != null)
        {
            timerUI.SetActive(false);
        }

        GameObject[] allObjects = FindObjectsOfType<GameObject>(true);
        foreach (GameObject obj in allObjects)
        {
            if (obj == null || obj == gameObject) continue;

            if (obj.name.IndexOf("Timer", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                obj.SetActive(false);
            }
        }
    }

    public void Update()
    {
        SyncPlayerSpriteSet(force: false);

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

    public void SetFrog(bool isFrog)
    {
        frog = isFrog;
        SyncPlayerSpriteSet(force: true);
    }

    private void SyncPlayerSpriteSet(bool force)
    {
        if (playerController == null)
        {
            playerController = FindObjectOfType<WorldPlayerController>();
        }

        if (playerController == null)
        {
            return;
        }

        if (!force && frog == lastAppliedFrogState)
        {
            return;
        }

        lastAppliedFrogState = frog;
        playerController.SetCharacterAnimationSet(!frog);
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
    private bool allPlatesPlaced() {
        if (this.placematStates.Values.Count == 0) return false;

        foreach(int state in this.placematStates.Values) {
            if ((state & 16) == 0) {
                return false;
            }
        }
        return true;
    }

    public int getPlacematState(int placematID) {
        if (this.frog && this.allPlatesPlaced()) {
            return 127;
        }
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
            if (this.pictureCoords[pictureName] == this.correctCoords[pictureName]) {
                score++;
            }
        }

        return score;
    }

    public string getWorldPortraitName(int n) {
        // n:
        // 0 = left
        // 1 = middle
        // 2 = right
        if (this.pictureCoords.Keys.Count != 0) {
            Vector3 coordsToBeFound;
            switch (n) {
                case 0:
                    coordsToBeFound = this.correctCoords["Queen"];
                    break;
                case 1:
                    coordsToBeFound = this.correctCoords["King"];
                    break;
                case 2:
                    coordsToBeFound = this.correctCoords["Frog"];
                    break;
                default:
                    coordsToBeFound = new Vector3(-1f, -1f, -1f);
                    break;
            }

            foreach(string name in this.pictureCoords.Keys) {
                if (this.pictureCoords[name] == coordsToBeFound) {
                    return name;
                }
            }
            return null;
        } else {
            switch (n) {
                case 0:
                    return "Queen";
                case 1:
                    return "King";
                case 2:
                    return "Frog";
                default:
                    return "";
            }
        }
    }

    //chopping game

    public void logChoppingScore(int score) {
        this.choppingScoreSum += score;
        this.vegetableCount++;
    }

    // scores

    private void calculateScores() {
        this.choreScores = new Dictionary<string, int>();
        this.pictureCoords ??= new Dictionary<string, Vector3>();
        this.correctCoords ??= new Dictionary<string, Vector3>();
        int score;

        //tablelaying
        int[] xs =  new int[] {1, 2, 4, 8, 16, 32, 64 };
        int placed = 0;
        int total = 0;
        foreach(int state in this.placematStates.Values) {
            foreach (int x in xs) {
                if ((state & x) != 0) {
                    placed++;
                }
                total++;
            }
        }
        int percentPlaced = placed / total;
        score = Mathf.Clamp(Mathf.RoundToInt(percentPlaced * 10f), 1, 10);
        this.choreScores["tableLaying"] = score;

        //memory
        int correct = (int) this.correctVsIncorrectInvitations.x;
        int incorrect = (int) this.correctVsIncorrectInvitations.y;
        int totalInvites = correct + incorrect;

        if (totalInvites > 0)
        {
            float percentCorrect = (float) correct / totalInvites;
            score = Mathf.Clamp(Mathf.RoundToInt(percentCorrect * 10f), 1, 10);
            this.choreScores["inviteSorting"] = score;
        }

        //sorting
        if (this.correctCoords.TryGetValue("Son", out Vector3 sonCorrect) &&
            this.pictureCoords.TryGetValue("Frog", out Vector3 frogCurrent) &&
            sonCorrect == frogCurrent) {
            this.choreScores["portraitPuzzle"] = -1;
        } else {
            score = 0;
            foreach (string name in this.pictureCoords.Keys) {
                if (this.correctCoords.TryGetValue(name, out Vector3 targetCoord) &&
                    this.pictureCoords[name] == targetCoord) {
                    score++;
                }
            }
            this.choreScores["portraitPuzzle"] = Mathf.Clamp(score, 1, 10);
        }

        //choppingGame
        if (this.vegetableCount > 0)
        {
            float meanChoppingScore = (float) this.choppingScoreSum / this.vegetableCount;
            score = Mathf.Clamp(Mathf.RoundToInt(meanChoppingScore), 1, 10);
            this.choreScores["choppingGame"] = score;
        }
    }

    //stats
    public string getStat(int n) {
        string stat = "";
        switch (n) {
            case 0: //Portraits Correct
                int correct = 0;
                foreach (string name in this.pictureCoords.Keys) {
                    if (this.pictureCoords[name] == this.correctCoords[name]) {
                        correct++;
                    }
                }
                stat = $"{correct}/{this.pictureCoords.Keys.Count}";
                break;
            case 1: //Cutlery Laid
                int[] xs =  new int[] {1, 2, 4, 8, 16, 32, 64 };
                int placed = 0;
                int total = 0;
                foreach(int state in this.placematStates.Values) {
                    foreach (int x in xs) {
                        if ((state & x) != 0) {
                            placed++;
                        }
                        total++;
                    }
                }
                stat = $"{placed}/{total}";
                break;
            case 2: //Invitations Correct
                stat = $"{this.correctVsIncorrectInvitations.x}/{this.correctVsIncorrectInvitations.x + this.correctVsIncorrectInvitations.y}";
                break;
            case 3: //Average Slice Width
                stat = $"{this.choppingScoreSum / this.vegetableCount}% of Vegtable Width";
                break;
        }

        return stat;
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

    public void startHawkTimer() {
        isTimerRunning = true;
    }

    public void EnterChore(string choreSceneName)
    {
        this.currentScene = choreSceneName;
        if (!this.isThisChoresFirstVisit()) {
            this.startHawkTimer();
        }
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
        if (!this.choreVisited(this.currentScene)) { // duplicate on purpose
            this.choresVisited.Add(this.currentScene);
        }
        SceneManager.LoadScene(worldSceneName);
    }

    public void RecieveClipboardTasks(List<TaskItem> tasks)
    {
        this.tasks = tasks;

        if (this.endingMaker == null)
        {
            this.endingMaker = new EndingMaker();
        }

        calculateScores();

        int endingNumber = this.endingMaker.decideEnding(this.choreScores, this.tasks);

        switch (endingNumber) {
            case 1:
                SceneManager.LoadScene("BadMouse");
                break;
            case 2:
                this.pukeEnding = true;
                SceneManager.LoadScene("BadMouse");
                break;
            case 3:
                SceneManager.LoadScene("Good-BadInvites");
                break;
            case 4:
                SceneManager.LoadScene("Good");
                break;
            case 5:
                SceneManager.LoadScene("Good");
                break;
            case 6:
                SceneManager.LoadScene("BadFrog");
                break;
            case 7:
                SceneManager.LoadScene("BadFrog-Pardoned");
                break;
        }
    }

    public bool isPukeEnding() {
        return pukeEnding;
    }

    public bool isFrog() {
        return frog;
    }
}