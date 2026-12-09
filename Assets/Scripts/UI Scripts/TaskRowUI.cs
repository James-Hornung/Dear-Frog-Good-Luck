using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
public class TaskRowUI : MonoBehaviour
{
    [SerializeField] private Button stateButton;
    [SerializeField] private Image iconImage;
    [SerializeField] private Sprite none;
    [SerializeField] private Sprite tick;
    [SerializeField] private Sprite cross;

    private TaskState currentState;
    private Action<TaskState> onStateChanged;
    // Start is called before the first frame update

    public void Initialize(TaskState initialState, Action<TaskState> onChanged)
    {
        onStateChanged = onChanged;
        SetState(initialState, invokeCallback: false);

        stateButton.onClick.RemoveAllListeners();
        stateButton.onClick.AddListener(CycleState);
    }
    private void CycleState()
    {
        TaskState next = currentState switch
        {
            TaskState.None => TaskState.Tick,
            TaskState.Tick => TaskState.Cross,
            _ => TaskState.None
        };

        SetState(next, invokeCallback: true);
    }

    private void SetState(TaskState newState, bool invokeCallback)
    {
        currentState = newState;
        if (iconImage != null)
        {
            iconImage.sprite = currentState switch
            {
                TaskState.Tick => tick,
                TaskState.Cross => cross,
                _ => none
            };
            iconImage.enabled = iconImage.sprite != null;
        }

        if (invokeCallback)
        {
            onStateChanged?.Invoke(currentState);
        }

    }
}
