using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TaskNPCObject : InteractableObject
{


    public GameTaskSO GameTaskSO;
    public string npcName;
    protected override void Interact()
    {
        DialogueUI.Instance.Show(npcName, GameTaskSO.diague);
    }
}
