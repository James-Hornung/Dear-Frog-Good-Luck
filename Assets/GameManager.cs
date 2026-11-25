using System;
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
    [SerializeField] string worldSceneName = "Memory Game";
    public float remainingTime;
    private bool isTimerRunning = false;

    // UI hooks
    public event Action<float> OnTimeChanged;
    public event Action OnTimeExpired;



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
        SceneManager.LoadScene(choreSceneName);
    }

    public void ExitChoreToWorld()
    {
        isTimerRunning = false;
        ResetTimerSpeed();
        SceneManager.LoadScene(worldSceneName);
    }
}
