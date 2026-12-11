using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class CutsceneManager : MonoBehaviour
{
    //public TMP_Text characterName;
    //public TMP_Text dialogueText;
    public Typewriter typeWriter;

    private string[] dialogueLines;
    private int currentLine = 0;

    public string gameplaySceneName;

    void Start() {
        dialogueLines = new string[] {
            "Where am I?",
            "This isn't the mall...",
            "The last thing I remember was meeting my friend at the mall...",
            "Then the power went off...",
            "I can't remember anything after that.",
            "What is this room?",
            "Wait... This looks like the old abandoned college that was shut down...",
            "My mom used to warn me about kids going missing all around the country.",
            "Some of them turned up dead... after being forced to play some kind of twisted unethical games",
            "This is not looking good.",
            "I gotta find a way out of here...",

        };
        DisplayLine();
    }

    public void AdvanceDialogue() {

        if(typeWriter.IsTyping){
            typeWriter.Complete();
            return;
        }

        currentLine++;
        if (currentLine < dialogueLines.Length) {
            DisplayLine();
        } else {
            SceneManager.LoadScene(gameplaySceneName);
        }
    }

    void DisplayLine() {
        
        typeWriter.Play(dialogueLines[currentLine]);
    }
}
