using UnityEngine;

public class Enemigo : MonoBehaviour
{
    [Header("Configuración de Ataque")]
    public int danoPorGolpe = 1;

    // Usamos OnTriggerEnter igual que en el apagador
    private void OnTriggerEnter(Collider otro)
    {
        // Si el objeto que entró a mi zona verde es el Jugador...
        if (otro.CompareTag("Player"))
        {
            // Buscamos el script de Vida que tiene el jugador
            VidaJugador vidaDelJugador = otro.GetComponent<VidaJugador>();

            // Si lo encontramos, le decimos que ejecute la función de daño
            if (vidaDelJugador != null)
            {
                vidaDelJugador.RecibirDano(danoPorGolpe);
            }
        }
    }
}