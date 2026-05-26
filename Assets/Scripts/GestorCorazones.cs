using UnityEngine;
using UnityEngine.UI;

public class GestorCorazones : MonoBehaviour
{
    public Image[] listaCorazones;

    public Sprite corazonLleno;
    public Sprite corazonVacio;

    public void ActualizarCorazones(int vidaActual)
    {
        for (int i = 0; i < listaCorazones.Length; i++)
        {
            if (i < vidaActual)
            {
                listaCorazones[i].sprite = corazonLleno;
            }
            else
            {
                listaCorazones[i].sprite = corazonVacio;
            }
        }
    }
}