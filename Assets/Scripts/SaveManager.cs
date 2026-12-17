using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine.SceneManagement;

// A class to store the data that will be saved and loaded in JSON format
[System.Serializable]
public class SaveData
{
    public List<string> collectedNotesJSON = new List<string>(); // A list to store the collected notes
    public List<string> collectedNoteIDsJSON = new List<string>(); // A list to store the unique identifiers of the collected notes
    public List<string> collectedNoteTitlesJSON = new List<string>(); // A list to store the titles of the collected notes

    public bool doorUnlocked; // A boolean to store the state of the door (locked/unlocked)
    public bool introSeen; // boolean to store if the intro has been viewed
    public bool gunCollected; // A boolean to store if the player collected the gun
    public RoomNavigation.Side currentSide; // The current side of the room that the player is on
    public string sceneName; // The current scene that the player is in
    public List<string> revealIDs = new List<string>(); // A list to store whcih reveals have happened in the room

}

// A class to manage saving and loading the game state
public class SaveManager : MonoBehaviour
{
    public NotebookManager notebookManager; // A reference to the NotebookManager script
    public KeyPadUI keyPadUI; // A reference to the KeyPadUI script
    public RoomNavigation roomNavigation; // A reference to the RoomNavigation script
    public OpeningScene openingScene; // reference to the OpeningScene script
    public List<Reveal> reveals; // A list of all the Reveals that have happened in the room
    public List<PaperPickup> paperPickedUp = new List<PaperPickup>(); // A list to store the papers that have been picked up by the player
    public static bool gunCollected;

    private string saveFilePath; // The path to the save file
    public static bool loadSavedGame = false;

    void Start()
    {
        saveFilePath = Application.persistentDataPath + "/savegame.json"; // Set the path to the save file
        if (loadSavedGame) {
            StartCoroutine(LoadSavedGame());
        }
    }

    public void SaveGame()
    {
        SaveData saveData = new SaveData(); // Create a new instance of the SaveData class

        // Save the collected notes, note IDs, and note titles from the NotebookManager
        saveData.collectedNotesJSON = notebookManager.collectedNotes;
        saveData.collectedNoteIDsJSON = notebookManager.collectedNoteIDs;
        saveData.collectedNoteTitlesJSON = notebookManager.collectedNoteTitles;

        // Save the state of the door from the KeyPadUI
        if (keyPadUI != null) {
            saveData.doorUnlocked = keyPadUI.doorUnlocked;
        }

        saveData.introSeen = openingScene.introSeen; 

        // Save the current side of the room from the RoomNavigation
        saveData.currentSide = roomNavigation.currentSide;

        // Save the current scene
        saveData.sceneName = SceneManager.GetActiveScene().name;

        // Save the revealIDs from the Reveal scripts
        foreach (Reveal reveal in reveals)
        {
            if (reveal.isRevealed)
            {
                saveData.revealIDs.Add(reveal.revealID);
            }
        }

        saveData.gunCollected = gunCollected;

        // Convert the SaveData object to a JSON string
        string json = JsonUtility.ToJson(saveData);

        File.WriteAllText(saveFilePath, json); // Write the JSON string to the save file

        Debug.Log("Game saved to " + saveFilePath); // Log a message to the console indicating that the game has been saved

    }

    public void LoadGame()
    {

        if(!File.Exists(saveFilePath))
        {
            Debug.LogWarning("Save file not found at " + saveFilePath);
            return; // If the save file does not exist, do nothing
        }

        // Convert the JSON string back to a SaveData object
        SaveData saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(saveFilePath));

        notebookManager.LoadNotes(saveData.collectedNotesJSON, saveData.collectedNoteIDsJSON, saveData.collectedNoteTitlesJSON); // Load the collected notes, note IDs, and note titles into the NotebookManager

        // Load the state of the door into the KeyPadUI
        if(keyPadUI != null && saveData.doorUnlocked)
        {
            keyPadUI.unlockDoor(); // Call the unlockDoor method to unlock the door;
        }

        if (saveData.introSeen)
        {
            openingScene.SkipIntro();
        }

        // Load the current side of the room into the RoomNavigation
        roomNavigation.setSide(saveData.currentSide); // Call the setSide method to set the current side of the room

        // Load the revealIDs into the Reveal scripts
        foreach (Reveal reveal in reveals)
        {
            if (saveData.revealIDs.Contains(reveal.revealID)) {
                reveal.DoReveal(); // Call the DoReveal method to reveal the objects
            }
        }

        foreach (PaperPickup paper in paperPickedUp)
        {
            if (saveData.collectedNoteIDsJSON.Contains(paper.paperID)) {
                paper.HidePaper(); // Call the HidePaper method to hide the note
            }
        }

        gunCollected = saveData.gunCollected;

    }

    IEnumerator LoadSavedGame() {
        yield return null;
        LoadGame();
        loadSavedGame = false;
    }

    public void ResetGame()
    {
        
        gunCollected = false;
        
        if(!File.Exists(saveFilePath))
        {
            Debug.LogWarning("Save file not found at " + saveFilePath);
            return; // If the save file does not exist, do nothing
        }
        
        File.Delete(saveFilePath); // Delete the save file
        
        // Log a message to the console indicating that the game has been reset
        Debug.Log("Game reset, save file deleted from " + saveFilePath); 

        // Reload the current scene to reset the game state
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void RestartGame()
    {
        // Reload the current scene to restart the game
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
