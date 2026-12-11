using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class EndingManager : MonoBehaviour
{
    public Typewriter typeWriter;
    private string[] dialogueLines;
    private int currentLine = 0;
    public string mainMenuSceneName;

    void Start() {
        if (SaveManager.gunCollected) {
            dialogueLines = new string[] {
                "The exit was finally within reach.",
                "I thought I was free.",
                "But before I could take another step, several figures emerged from the darkness.",
                "I recognized them. They were members of the organization responsible for everything that had happened inside the college.",
                "They had no intention of letting me leave.",
                "I backed away, desperately trying to find a way out.",
                "Then I remembered.",
                "The gun.",
                "My hands were shaking as I reached for it. I didn't want to use it. I didn't want to hurt anyone.",
                "But they were coming closer.",
                "I had to survive.",
                "I pulled the trigger.",
                "One by one, they fell. The hallway fell silent.",
                "I stood there, staring at what I had done.",
                "I was alive.",
                "I was finally going home.",
                "But I knew I would never forget what happened here."
            };
        } else {
            dialogueLines = new string[] {
                "The exit was finally within reach.",
                "I thought I was free.",
                "But before I could take another step, several figures emerged from the darkness.",
                "I recognized them. They were members of the organization responsible for everything that had happened inside the college.",
                "They had no intention of letting me leave.",
                "I backed away, desperately searching for something to defend myself with.",
                "Nothing.",
                "I had nothing.",
                "They kept approaching. I tried to run, but there was nowhere left to go.",
                "I didn't want to die.",
                "I just wanted to go home.",
                "I'm sorry..."
            };
        }
        DisplayLine();
    }

    public void AdvanceDialogue() {
        if (typeWriter.IsTyping) {
            typeWriter.Complete();
            return;
        }
        currentLine++;
        if (currentLine < dialogueLines.Length) {
            DisplayLine();
        } else {
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }

    void DisplayLine() {
        typeWriter.Play(dialogueLines[currentLine]);
    }
}
