using UnityEngine;

public class LockerPuzzle : MonoBehaviour
{
    public enum LockerPart {
        Chains,
        OuterDoor,
        InnerPanel
    }

    public InventoryManager inventoryManager;
    public DialogueManager dialogueManager;
    public string wrongItemMessage = "That didn't work...";
    private int currentStage = 0;

    [Header("Required Items")]
    public InventoryItem boltCutters;
    public InventoryItem key;
    public InventoryItem screwdriver;

    [Header("Locker Objects")]
    public GameObject chains;
    public GameObject outerDoor;
    public GameObject innerDoor;
    public GameObject[] innerPanels;

    [Header("Locker Contents")]
    public GameObject gun;
    public GameObject note;

    void Start() {
        // Hide the locker contents until the player completes the puzzle
        gun.SetActive(false);
        note.SetActive(false);
        innerDoor.SetActive(false);
    }

    public void TryUseItem(LockerPart part) {
        if (OpeningScene.isPlaying) {
            return;
        }
        InventoryItem selected = inventoryManager.selectedItem;
        // Check if the player has an item selected
        if (selected == null) {
            return;
        }
        switch (currentStage) {
            case 0:
                if (part == LockerPart.Chains) {
                    UseRequiredItem(boltCutters);
                } else {
                    ShowMessage("The locker is still chained shut.");
                }
                break;
            case 1:
                  if (part == LockerPart.OuterDoor) {
                    UseRequiredItem(key);
                } else {
                    ShowMessage("The locker refuses to open.");
                }
                break;
            case 2:
                if (part == LockerPart.InnerPanel) {
                    UseRequiredItem(screwdriver);
                } else {
                    ShowMessage("There's something covering the compartment.");
                }
                break;    
        }
    }

    void UseRequiredItem(InventoryItem requiredItem) {
        InventoryItem selected = inventoryManager.selectedItem;
        // Check if the item is correct
        if (requiredItem == null || selected.itemName != requiredItem.itemName) {
            ShowMessage(wrongItemMessage);
            return;
        }
        inventoryManager.RemoveItem(selected); // Consume the item
        currentStage++; // Advance the stage
        if (currentStage == 1) {
            chains.SetActive(false);
            ShowMessage("The chains fall down.");
        } else if (currentStage == 2) {
            outerDoor.SetActive(false);
            innerDoor.SetActive(true);
            ShowMessage("The locker swings open.");
        } else if (currentStage == 3) {
            foreach (GameObject panel in innerPanels) {
                panel.SetActive(false);
            }
            gun.SetActive(true);
            note.SetActive(true);
            ShowMessage("Are these the emergency supplies?");
        }
    }

    void ShowMessage(string message) {
        dialogueManager.ShowDialogue(message);
    }
}
