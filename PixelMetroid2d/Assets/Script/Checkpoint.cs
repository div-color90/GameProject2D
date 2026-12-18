using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Checkpoint : MonoBehaviour
{
    [SerializeField] private Transform puntoReaparicion;
    [SerializeField] private SpriteRenderer spriteQueCambiaColor;  // la bandera
    [SerializeField] private Color colorActivado = Color.green;
    [SerializeField] private Sprite spriteActivado;                // imagen al activarse

    private bool activado;

    private void Awake()
    {
        if (spriteQueCambiaColor == null)
            spriteQueCambiaColor = GetComponentInChildren<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (activado || !otro.CompareTag("Player")) return;

        if (otro.TryGetComponent(out MovimientoJugador jugador))
        {
            jugador.CambiarSpawn(puntoReaparicion != null ? puntoReaparicion : transform);
            activado = true;

            if (spriteQueCambiaColor != null)
            {
                if (spriteActivado != null)
                    spriteQueCambiaColor.sprite = spriteActivado;
                else
                    spriteQueCambiaColor.color = colorActivado;
            }
        }
    }
}