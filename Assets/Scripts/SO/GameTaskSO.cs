using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum GameTaskState
{
    Waiting,
    Executing,
    Completed,
    End
}
[CreateAssetMenu()]
public class GameTaskSO:ScriptableObject
{
    public GameObject state;

    public string[] diague;

    public ItemSO startReward;
    public ItemSO endReward;
}
