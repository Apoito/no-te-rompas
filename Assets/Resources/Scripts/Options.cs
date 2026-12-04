using UnityEngine;

public class Options : MonoBehaviour
{
    //Bloque Variables
    public bool isOn = false; //= es asignacion
    public GameObject OptionsPanel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() // La aduana al empezar
    {
        isOn = false;
        OptionsPanel.SetActive(false);
    }

    public void OpenOptionsPanel ()
    {
        if(isOn == false) //== compara
        {
            isOn = true;
            Debug.Log("He abierto oole");
            //Panel on
            OptionsPanel.SetActive(true);
        }
        else //NO cumple el if
        {
            isOn = false;
            Debug.Log("He cerrao oole");
            OptionsPanel.SetActive(false);
        }
    }

}
