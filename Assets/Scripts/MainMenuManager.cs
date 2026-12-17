using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public class MainMenuManager : MonoBehaviour
{
    public GameObject settingsPanel;
    public GameObject continueButton;
    private string saveFilePath;

    void Start() {
        Time.timeScale = 1f;
        saveFilePath = Application.persistentDataPath + "/savegame.json";
        // Check if there's a valid save
        if (File.Exists(saveFilePath)) {
            SaveData data = JsonUtility.FromJson<SaveData>(File.ReadAllText(saveFilePath));
            continueButton.SetActive(data != null && !string.IsNullOrEmpty(data.sceneName));
        } else {
            continueButton.SetActive(false);
        }
        settingsPanel.SetActive(false);
    }

    public void NewGame() {
        
        SaveManager.gunCollected = false; 
        // Delete the previous save
        if (File.Exists(saveFilePath)) {
            File.Delete(saveFilePath);
        }
        Time.timeScale = 1f;
        SceneManager.LoadScene("OpeningCutscene");
    }

    public void ContinueGame() {
        // Check if there's a valid save
        if (!File.Exists(saveFilePath)) {
            return;
        }
        SaveData data = JsonUtility.FromJson<SaveData>(File.ReadAllText(saveFilePath));
        if (data != null && !string.IsNullOrEmpty(data.sceneName)) {
            SaveManager.loadSavedGame = true;
            Time.timeScale = 1f;
            SceneManager.LoadScene(data.sceneName);
        }
    }

    public void OpenSettings() {
        settingsPanel.SetActive(true);
    }

    public void CloseSettings() {
        settingsPanel.SetActive(false);
    }

    public void QuitGame() {
        Application.Quit();
    }
}
