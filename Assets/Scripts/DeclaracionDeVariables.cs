using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeclaracionDeVariables : MonoBehaviour
{

    public int numero_entero = 10;
    public float numero_decimal = 2.5f;
    public string texto = "soy yoni";
    public bool es_verdadero = true;
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Valor int: " + numero_entero);
        Debug.Log("Valor float: " + numero_decimal);
        Debug.Log("Valor string: " + texto);
        Debug.Log("Valor bool: " + es_verdadero);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
