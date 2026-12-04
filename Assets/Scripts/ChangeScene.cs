using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeScene : MonoBehaviour
{
    // A escena main
    public void GoMenu()
    {
        SceneManager.LoadScene("Gameplay"); //Lo llama
    }
}
