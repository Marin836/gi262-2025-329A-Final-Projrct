using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour
{
    [Header("UI References")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI npcText;
    public Transform choiceContainer;
    public Button choiceButtonPrefab; // ลาก Prefab ปุ่มตัวเลือกมาใส่
    public GameObject closeButtonDialogue;
    private DialogueSequen InterractNpcSequen;
    public static bool IsDialogueOpen = false;

    // เก็บปุ่มที่ถูกสร้างขึ้น เพื่อนำไปทำลาย/ซ่อนในภายหลัง
    private List<Button> activeButtons = new List<Button>();

    private void Start()
    {
        dialoguePanel.SetActive(false);
    }

    public void Setup(DialogueSequen sequen)
    {
        IsDialogueOpen = true;

        Debug.Log("DIALOGUE SETUP CALLED");

        this.InterractNpcSequen = sequen;

        dialoguePanel.SetActive(true);
        gameObject.SetActive(true);

        InterractNpcSequen.currentNode = InterractNpcSequen.tree.root;

        ShowDialogue(InterractNpcSequen.currentNode);

        closeButtonDialogue.SetActive(false);
    }

    public void ShowDialogue(DialogueNode node)
    {
        if (node == null) return;

        if (dialoguePanel != null && !dialoguePanel.activeSelf)
        {
            dialoguePanel.SetActive(true);
        }

        npcText.gameObject.SetActive(true);
        npcText.text = node.text ?? string.Empty;

        ClearChoices();

        if (node.nexts != null)
        {
            var choices = new List<string>(node.nexts.Keys);
            for (int i = 0; i < choices.Count; i++)
            {
                CreateChoiceButton(choices[i], i);
            }
        }

        // บังคับอัปเดต Layout ให้ RectTransform และ TMP คำนวณขนาดให้เสร็จเรียบร้อย
        Canvas.ForceUpdateCanvases();
        if (choiceContainer is RectTransform containerRect)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(containerRect);
        }
    }

    private void CreateChoiceButton(string text, int index)
    {
        Debug.Log("CREATE BUTTON: " + text);

        Button newButton = Instantiate(choiceButtonPrefab, choiceContainer);

        TextMeshProUGUI buttonText =
            newButton.GetComponentInChildren<TextMeshProUGUI>(true);

        if (buttonText != null)
        {
            buttonText.gameObject.SetActive(true);
            buttonText.text = text;
            buttonText.color = Color.black;
            Debug.Log("BUTTON TEXT SET: " + buttonText.text);
        }
        else
        {
            Debug.LogError("ไม่พบ TextMeshPro ใน Button Prefab");
        }

        newButton.onClick.AddListener(() => OnChoiceSelected(index));

        activeButtons.Add(newButton);
    }

    private void ClearChoices()
    {
        foreach (Button button in activeButtons)
        {
            if (button != null)
            {
                button.gameObject.SetActive(false);
                Destroy(button.gameObject);
            }
        }
        activeButtons.Clear();
    }

    private void OnChoiceSelected(int index)
    {
        Debug.Log("กดตัวเลือกแล้ว: " + index);
        InterractNpcSequen.SelectChoice(index);
    }
    public void ShowCloseButtonDialog() {
        closeButtonDialogue.gameObject.SetActive(true);
    }
    public void HideDialogue()
    {
        IsDialogueOpen = false;
        dialoguePanel.SetActive(false);
        ClearChoices();
    }


}
