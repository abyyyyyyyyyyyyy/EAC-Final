using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class EnvironmentManager : MonoBehaviour
{
    public GameObject[] paredes;
    public Pared[] paredesScripts;

    //encontrar en la escena todos los objetos tageados como "Pared"
    //y agregarlos a un array llamado "paredes"

    //al iniciar la escena deben desactivarse todos los elementos del array
    //agregar a un array de tipo Pared todos los elementos de la escena
    //que tengan ese script

    //Asignar a la propiedad del script que definieron
    //un valor aleatorio entre un minimo y un maximo arbitrario

    //agregar elementos a los array debe hacerse amyes de desactivarlos

    void Start()
    {
        paredes = GameObject.FindGameObjectsWithTag("Pared");
        paredesScripts = FindObjectsOfType<Pared>();
        SetRandomHumedad();
        DeactivateAllParedes();
    }
    void SetRandomHumedad()
    {
        for (int i = 0; i < paredesScripts.Length; i++)
        {
            paredesScripts[i].humedad = Random.Range(1, 11);
        }
    }
    void DeactivateAllParedes()
    {
        for (int i = 0; i < paredes.Length; i++)
        {
            paredes[i].SetActive(false);
        }
    }

}