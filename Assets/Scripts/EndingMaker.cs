using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class EndingMaker
{
    private float hawkHappiness = 50f; // between 0 and 100
    private float frogBadEnd = 100f;
    private float mouseBadEnd = 0f;
    private float centerTarget = 50f;
    private float baseScore = 10f;

    private int calcTaskScoreModifier(int score)
    {
        int[] scoreModifiers = {-5, -4, -3, -2, -1, 1, 2, 3, 4, 5};
        int index = Mathf.Clamp(score - 1, 0, scoreModifiers.Length - 1);
        return scoreModifiers[index];
    }



    private int getEndingBandFromScore(float hawkHappiness)
    {
        float lowerThird = 100f/3;
        float middleThird = 2*lowerThird;

        if (hawkHappiness <= lowerThird)  return 1;
        if (hawkHappiness <= middleThird) return 2;
        if (hawkHappiness <= 100f) return 3;
        return 3;
    }

    private float UpdateHawkHappiness(float currentHappiness, int taskScore, TaskState taskState)
    {

        if (taskScore == 0)
        {
            return currentHappiness;
        }

        if(taskScore == -Mathf.Infinity)
        {
            return currentHappiness;
        }

        float target;

        if (taskState == TaskState.Tick)
        {
            target = taskScore > 0 ? centerTarget : frogBadEnd;
        }
        else
        {
            target = taskScore < 0 ? mouseBadEnd : frogBadEnd;
        }

        float delta = Mathf.Abs(taskScore) * baseScore;
        return Mathf.MoveTowards(currentHappiness, target, delta);
    }
    public int decideEnding(Dictionary<string, int> choreScore, List<TaskItem> tasks )
    /*
    Returns an int representing the relevant ending. The mappings for which are as follows:
    1: bad mouse end
    2: bad mouse end, mouse survives due to food poisoning
    3: good ending, dinner party goes well, wrong invites sent
    4: good ending, dinner party goes well, right invites sent
    5: good ennding, dinner party goes poorly
    6: bad frog end
    7: pardoned frog end
    */
    {
        hawkHappiness = 50f;
        choreScore ??= new Dictionary<string, int>();

        //Chores Should be normalised to be between 1 and 10 (-ve numbers being reserved for ending markers)
        // Missing chores default to 3 (-3 modifier, middle of the negative modifiers)
        int rawTableScore = choreScore.TryGetValue("tableLaying", out int t) ? t : 3;
        int tableTaskScore = calcTaskScoreModifier(rawTableScore);

        int rawInviteScore = choreScore.TryGetValue("inviteSorting", out int i) ? i : 3;
        int inviteTaskScore = calcTaskScoreModifier(rawInviteScore);

        int rawPortraitScore = choreScore.TryGetValue("portraitPuzzle", out int p) ? p : 3;
        int portraitTaskScore = (rawPortraitScore == -1) ? 0 : calcTaskScoreModifier(rawPortraitScore);

        int rawChoppingScore = choreScore.TryGetValue("choppingGame", out int c) ? c : 3;
        int choppingTaskScore = calcTaskScoreModifier(rawChoppingScore);

        TaskItem chopping = new TaskItem { taskName = "we fucked up", state =TaskState.Cross};

        if (tasks != null)
        {
            foreach(TaskItem task in tasks)
            {

                if (task.taskName == "Dining table ready for the royal banquet.")
                {
                    hawkHappiness = UpdateHawkHappiness(hawkHappiness, tableTaskScore, task.state);
                    TaskItem table = task;
                }else if (task.taskName == "Food prepped in the kitchen")
                {
                    hawkHappiness = UpdateHawkHappiness(hawkHappiness, choppingTaskScore, task.state);
                    chopping = task;
                }else if (task.taskName == "Guest list sorted correctly")
                {
                    hawkHappiness = UpdateHawkHappiness(hawkHappiness, inviteTaskScore, task.state);
                    TaskItem invite = task;
                }
                else
                {
                    hawkHappiness = UpdateHawkHappiness(hawkHappiness, portraitTaskScore, task.state);
                    TaskItem portrait = task;
                }
            }
        }

        int endingBand = getEndingBandFromScore(hawkHappiness);

        if (endingBand == 1)
        {
            switch(chopping.state)
            {
                case TaskState.Cross:
                    return 1;
                case TaskState.Tick:
                    return 2;

            }
        }else if (endingBand == 2)
        {
            if (rawTableScore > 5)
            {
                if (rawInviteScore <= 5)
                {
                    return 3;
                }
                else
                {
                    return 4;
                }
            }
            else
            {
                return 5;
            }
        }else
        {
            if (!(rawPortraitScore == -1))
            {
                return 6;
            }
            return 7;

        }
        return -1;
    }
}