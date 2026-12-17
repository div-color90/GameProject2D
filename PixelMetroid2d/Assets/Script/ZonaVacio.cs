using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class ZonaVacio : MonoBehaviour
{
    [SerializeField] private bool quitarVida = true;

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (!otro.CompareTag("Player")) return;
        if (!otro.TryGetComponent(out MovimientoJugador jugador)) return;

        if (quitarVida)
            jugador.QuitarVida();

        jugador.ReaparecerJugador();
    }
}
