using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeGame: MonoBehaviour
{
    // A escena main
    public void GoGame()
    {
        SceneManager.LoadScene("Menu"); //Lo llama
    }
}

