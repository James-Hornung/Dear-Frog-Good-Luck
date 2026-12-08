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
}
