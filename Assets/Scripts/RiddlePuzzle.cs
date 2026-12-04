using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UI;

public class RiddlePuzzle : MonoBehaviour
{
    private int currentStage = 0; // Tracks the current stage of the puzzle
    public GameObject[] strangerSprites; // The sprites of the stranger
    public InventoryItem[] puzzleItems; // The items required to solve the puzzle
    public InventoryManager inventoryManager;
    public DialogueManager dialogueManager;
    public GameObject gameOverScreen;
    private bool gameOver = false;
    public GameObject gameWinScreen;
    public GameObject highlight;
    private int wrongAttempts = 0; // Tracks the number of times the player used the wrong item on the stranger
    private int maxWrongAttempts = 3; // The max number of times the player can use the wrong item on the stranger

    // Dialogue responses for each correct item
    [TextArea(2, 4)]
    public string[] dialogueResponses;

    // Dialogue responses for each incorrect item
    [TextArea(2, 4)]
    public string[] wrongItemResponses;

    // Cutscene for the last puzzle item
    [Header("Knife Cutscene")]
    public Image redFlash;
    public float flashDuration = 0.2f;
    public float fadeDuration = 1.0f;
    private bool cutscenePlaying = false;
    private int cutsceneDialogueIndex = 0;
    private string[] cutsceneLines;
    private Sprite[] cutsceneSprites;
    public Sprite Mika;
    public Sprite Rufus;
    public GameObject cutsceneAdvanceButton;

    void Start() {
        for (int i = 0; i < strangerSprites.Length; i++) {
            strangerSprites[i].SetActive(i == 0);
        }
    }

    public void TryUseItem() {
        // Check if the game is over or the puzzle is already finished
        if (gameOver || cutscenePlaying || currentStage >= puzzleItems.Length) {
            return;
        }
        // Check if the player can use an item on the stranger
        if (inventoryManager.items == null || inventoryManager.items.Count == 0 || inventoryManager.selectedItem == null) {
            return;
        }
        InventoryItem selected = inventoryManager.selectedItem;
        // Check if the selected item is correct
        if (selected.itemName == puzzleItems[currentStage].itemName) {
            // Check if this is the final item
            bool isFinalItem = currentStage == puzzleItems.Length - 1;
            if (!isFinalItem) {
                dialogueManager.ShowDialogue(dialogueResponses[currentStage]); // Display the response
            }
            inventoryManager.RemoveItem(selected); // Remove the used item from the inventory
            currentStage++; // Go to the next stage
            // Update the Stranger's sprite
            int spriteIndex = Mathf.Min(currentStage, strangerSprites.Length - 1);
            for (int i = 0; i < strangerSprites.Length; i++) {
                strangerSprites[i].SetActive(i == spriteIndex);
            }
            // If this is the final item, play the cutscene
            if (isFinalItem) {
                StartCoroutine(PlayCutscene());
                return;
            }
        } else {
            wrongAttempts++; 
            // Display the response
            int responseIndex = wrongAttempts - 1;
            if (responseIndex < wrongItemResponses.Length) {
                dialogueManager.ShowDialogue(wrongItemResponses[responseIndex]);
            }
            if (wrongAttempts >= maxWrongAttempts) {
                gameOver = true;
                gameOverScreen.SetActive(true); // The player used the wrong item too many times
            }
        }
    }

    void OnMouseDown() {
        if (gameOver || cutscenePlaying) {
            return;
        }
        TryUseItem();
    }

    void WinPuzzle() {
        SceneManager.LoadScene("BossFight");
        //gameWinScreen.SetActive(true);
    }

    void OnMouseEnter() {
        highlight.SetActive(true);
    }

    void OnMouseExit() {
        highlight.SetActive(false);
    }

    IEnumerator PlayCutscene() {
        cutscenePlaying = true;
        // The screen flashes red
        redFlash.gameObject.SetActive(true);
        redFlash.color = new Color(1, 0, 0, 0.8f);
        yield return new WaitForSeconds(flashDuration);
        // Fade out the red screen
        float elapsedTime = 0;
        while (elapsedTime < fadeDuration) {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Lerp(0.8f, 0f, elapsedTime / fadeDuration);
            redFlash.color = new Color(1, 0, 0, alpha);
            yield return null;
        }
        redFlash.color = new Color(1, 0, 0, 0);
        redFlash.gameObject.SetActive(false);

        cutsceneLines = new string[] {
            "Wait... what did I just do?",
            "That's... that's a person...",
            "I didn't know. I swear I didn't know...",
            "Mika...",
            "We need to leave.",
            "Sounds like someone is on the other side of the door",
            "Get your knife ready. You might have to kill another person to get out of here."
        };

        cutsceneSprites = new Sprite[] {
            Mika,
            Mika,
            Mika,
            Rufus,
            Rufus,
            Rufus,
            Rufus
        };

        cutsceneDialogueIndex = 0;

        dialogueManager.ShowDialogue(cutsceneLines[cutsceneDialogueIndex], cutsceneSprites[cutsceneDialogueIndex]);
        cutsceneAdvanceButton.SetActive(true);
    }

    public void AdvanceCutscene() {
        if (!cutscenePlaying) {
            return;
        }
        cutsceneDialogueIndex++;
        // Check if there are more dialogue lines
        if (cutsceneDialogueIndex < cutsceneLines.Length) {
            dialogueManager.ShowDialogue(cutsceneLines[cutsceneDialogueIndex], cutsceneSprites[cutsceneDialogueIndex]);
        } else {
            dialogueManager.CloseDialogue();
            cutsceneAdvanceButton.SetActive(false);
            cutscenePlaying = false;
            WinPuzzle();
        }
    }
}
