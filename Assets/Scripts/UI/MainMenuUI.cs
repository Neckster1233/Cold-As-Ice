using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
public class MainMenuUI : MonoBehaviour
{
    public GameObject SettingsPanel;
    
    public void PlayGame()
    {
        // Load the main game scene
        SceneManager.LoadScene("GamePlay");
    }

    public void QuitGame()
    {
        // If running in the Unity editor, stop playing
        UnityEditor.EditorApplication.isPlaying = false;
        // Quit the application
        Application.Quit();
    }

    public void SettingsMenu()
    {
        SettingsPanel.SetActive(true);
    }

    public void Back()
    {
        SettingsPanel.SetActive(false);
    }
}
