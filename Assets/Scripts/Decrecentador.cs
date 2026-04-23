using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class Decrecentador : MonoBehaviour
{
    public TextMeshProUGUI Txt_Resultado;
    public TMP_InputField Input_ingeseNumero;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void decrecentar()
    {
        int numero = int.Parse(Input_ingeseNumero.text);
        int Resultado = numero - 1;
        Txt_Resultado.text = "Resultado: " + Resultado.ToString();
        if (numero > 0)
        {
            numero -= 1;
        }
        else
        {
            numero = 0;
        }
        Input_ingeseNumero.text = numero.ToString();
        Txt_Resultado.text = "Resultado: " + numero.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
