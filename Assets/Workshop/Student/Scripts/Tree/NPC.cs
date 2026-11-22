using Solution;
using UnityEngine;

public class NPC : Identity
{
    public DialogueUI dialogueUI;
    public DialogueSequen dialogueSeauen;
    public bool canTalk = true;

    public override bool Hit()
    {
        if (canTalk)
        {
            if (mapGenerator == null)
            {
                Debug.LogWarning("NPC ไม่มี MapGenerator");
                return false;
            }

            dialogueSeauen.SetHint(mapGenerator.GetQuestHint());
            dialogueSeauen.dialogueUI = dialogueUI;

            dialogueUI.Setup(dialogueSeauen);

            return false;
        }

        Debug.Log("I not need to talk to you");
        return false;
    }
}