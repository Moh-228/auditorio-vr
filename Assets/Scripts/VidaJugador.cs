using UnityEngine;

public class VidaJugador : MonoBehaviour
{
    public int corazonesActuales = 3;
    public int corazonesMaximos = 3;

    public GestorCorazones gestorCorazones;

    public void RecibirDano(int cantidad)
    {
        corazonesActuales -= cantidad;

   
        corazonesActuales = Mathf.Clamp(corazonesActuales, 0, corazonesMaximos);

        if (gestorCorazones != null)
        {
            gestorCorazones.ActualizarCorazones(corazonesActuales);
        }

        if (corazonesActuales <= 0)
        {
            Debug.Log("¡Game Over!");
        }
    }
}