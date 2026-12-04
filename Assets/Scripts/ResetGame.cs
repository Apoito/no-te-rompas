using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeReset : MonoBehaviour
{
    // A escena main
    public void GoReset()
    {
        SceneManager.LoadScene("Gameplay"); //Lo llama
    }
}

