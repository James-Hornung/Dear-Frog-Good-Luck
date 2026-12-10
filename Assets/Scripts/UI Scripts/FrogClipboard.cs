using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using TMPro;

public enum TaskState {
    None,
    Tick,
    Cross
}

[Serializable]
public struct TaskItem
{
    public string taskName;
    public TaskState state;
}
public class FrogClipboard : MonoBehaviour
{

    [Header("Clipboard Items")]
    [SerializeField] private List<TaskItem> taskList = new List<TaskItem>();
    [SerializeField] private GameObject task;
    [SerializeField] private Transform rowContainer;
    [SerializeField] private GameObject clipPanel;

    [Header("Game Manager")]
    [SerializeField] private GameManager gameManager;
    void Start()
    {

        RebuildRows();
    }

    public void RebuildRows()
    {
        for (int i = rowContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(rowContainer.GetChild(i).gameObject);
        }

        for (int i = 0; i < taskList.Count; i++)
        {
            int index = i;
            TaskItem item = taskList[index];

            GameObject rowObj = Instantiate(task, rowContainer);

            TMP_Text label = rowObj.GetComponentInChildren<TMP_Text>();
            if (label != null)
            {
                label.text = item.taskName;
            }

            TaskRowUI rowUI = rowObj.GetComponent<TaskRowUI>();
            if (rowUI != null)
            {
                rowUI.Initialize(item.state, newState => UpdateTaskState(index, newState));
            }
        }
    }

    private void UpdateTaskState(int index, TaskState newState)
    {
        TaskItem updated = taskList[index];
        updated.state = newState;
        taskList[index] = updated;
    }

    public bool CanSendClipboard()
    {
        foreach (TaskItem item in taskList)
        {
            if (item.state == TaskState.None)
            {
                return false;
            }
        }
        return true;
    }
    public void SendClipboardToGameManager()
    {
        if (!CanSendClipboard()) return;

        GameManager targetManager = gameManager != null ? gameManager : GameManager.Instance;
        if (targetManager == null) return;

        targetManager.RecieveClipboardTasks(new List<TaskItem>(taskList));
        if (clipPanel != null)
        {
            clipPanel.SetActive(false);
        }
    }
    public IEnumerator SendClipboardRoutine()
    {
        yield return null;
        SendClipboardToGameManager();
    }
}
