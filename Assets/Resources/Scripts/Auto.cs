using UnityEngine;
using System.Collections;
public class Auto : MonoBehaviour
{
    //Variables
    public GameObject[] BloquesColores;
    public bool flag;
    private Coroutine miCorrutina;

    public bool EnableManual = false;
    public GameObject Button2;

    public GameObject Button3;
    public bool EnableAuto = true;

    //BUTTON 2
    void Start() // La aduana al empezar
    {
        EnableManual = false;
        Button2.SetActive(false);
        Button3.SetActive(true);
    }

    public void ActivarManual()
    {
        if (EnableManual == false) //== compara
        {
            EnableManual = true;
            Button2.SetActive(true);
            Button3.SetActive(false);
        }
        else //NO cumple el if
        {
            EnableManual = false;
            Button2.SetActive(false);
            Button3.SetActive(true);
        }
    }

    //BUTTON 3
    void StartAuto() // La aduana al empezar
    {
        EnableAuto = false;
        Button2.SetActive(true);
        Button3.SetActive(false);
    }

    public void EnableAuto2()
    {
        if (EnableAuto == false) //== compara
        {
            EnableManual = true;
            Button2.SetActive(false);
            Button3.SetActive(true);
        }
        else //NO cumple el if
        {
            EnableAuto = false;
            Button2.SetActive(true);
            Button3.SetActive(false);
        }
    }








    //Corrutina
    private IEnumerator FuncionAutomatico()
    {
        Bloque1();
        yield return new WaitForSeconds(2.5f);
        Bloque2();
        yield return new WaitForSeconds(2.5f);
        Bloque3();
        yield return new WaitForSeconds(2.5f);
        flag = false;
        IniciarAutomatico();
    }
    //Inicia corrutina
    public void IniciarAutomatico()
    {
        if(flag == false)
        {
            flag = true;
            //Corrutina
            miCorrutina = StartCoroutine(FuncionAutomatico());
        }
    }

    public void DetenerCorrutinas()
    {
        //Detiene corrutinas
        StopCoroutine(miCorrutina);
        //Buena practica
        flag = false;
        miCorrutina = null;

    }

    public void DetenerUnaCorrutina()
    {
        //Detiene corrutina especificada
        StopCoroutine(miCorrutina);
        flag = false;
        miCorrutina = null;
    }



    public void Bloque1()
    {
        //Indice 0 array (rojo), se enciende
        BloquesColores[0].SetActive(true);
        //1 y 2 (amarillo/verde) y los apago
        BloquesColores[1].SetActive(false);
        BloquesColores[2].SetActive(false);
    }
    public void Bloque2()
    {
        
        BloquesColores[0].SetActive(false);
        //
        BloquesColores[1].SetActive(true);
        //
        BloquesColores[2].SetActive(false);
    }
    public void Bloque3()
    {
        
        BloquesColores[0].SetActive(false);
        BloquesColores[1].SetActive(false);
        //
        BloquesColores[2].SetActive(true);
    }


}
