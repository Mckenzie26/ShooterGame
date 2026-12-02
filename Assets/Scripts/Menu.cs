using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour

{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void StartGame()
    {
        SceneManager.LoadScene(1);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = false;

    }
    
    

        // Start is called once before the first execution of Update after the MonoBehaviour is created
      
        public void PlayAgain()
    {
        SceneManager.LoadScene(0);

    }

    public void QuitGame()
    {
        Application.Quit();
    }
}   
