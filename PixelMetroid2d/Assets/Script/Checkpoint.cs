using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Checkpoint : MonoBehaviour
{
    [SerializeField] private Transform puntoReaparicion;   
    [SerializeField] private Color colorActivado = Color.green;

    private bool activado;
    private SpriteRenderer sprite;

    private void Awake()
    {
        sprite = GetComponentInChildren<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (activado || !otro.CompareTag("Player")) return;

        if (otro.TryGetComponent(out MovimientoJugador jugador))
        {
            jugador.CambiarSpawn(puntoReaparicion != null ? puntoReaparicion : transform);
            activado = true;
            if (sprite != null) sprite.color = colorActivado;
        }
    }
}
