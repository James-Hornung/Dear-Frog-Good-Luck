using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class EndingMaker : MonoBehaviour
{
    private float hawkHappiness = 50; // between 0 and 100
    public int DecideEnding(Dictionary<string, int> choreScore, List<TaskItem> tasks )
    {
        int rawTableScore = choreScore["tableLaying"];
        int rawInviteScore = choreScore["inviteSorting"];
        int rawPortraitScore = choreScore["portraitPuzzle"];
        int rawChoppingScore = choreScore["choppingGame"];


        // Calculate Table Laying

        // Calculate Invitations

        // Calculate Portraits

        // Calculate Chopping

        //Take hawkHappiness and special cons:

        switch (choreScore, hawkHappiness)
        {
        }
        return 1;
    }

}