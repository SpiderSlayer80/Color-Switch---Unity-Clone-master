using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartButton : MonoBehaviour {
    
    // This method will be called by the restart button
    public void RestartGame() {
        SceneManager.LoadScene("Game");
    }
}