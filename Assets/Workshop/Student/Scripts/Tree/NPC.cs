using Solution;
using UnityEngine;

public class NPC : Identity
{
    public DialogueUI dialogueUI;
    public DialogueSequen dialogueSeauen;
    public bool canTalk = true;

    public override bool Hit()
    {
        if (dialogueSeauen == null || dialogueUI == null)
        {
            Debug.LogWarning("NPC ยังไม่ได้ลาก DialogueSequen หรือ DialogueUI มาใส่");
            return false;
        }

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