using UnityEngine;
using UnityEngine.SceneManagement; // Required for scene transitions

/// <summary>
/// Simple UI controller for the Win/Menu screens.
/// </summary>
public class MenuController : MonoBehaviour
{
    /// <summary>
    /// Reloads the main game scene. 
    /// Make sure to assign this method to the Button's "OnClick" event in Inspector.
    /// </summary>
    public void RestartGame()
    {
        // Reset time scale in case the game was paused
        Time.timeScale = 1; 

        // Load the main gameplay scene by name or index
        SceneManager.LoadScene("_Scene_0"); 
    }

    /// <summary>
    /// Exits the application. Useful for final builds.
    /// </summary>
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Game closed.");
    }
}

