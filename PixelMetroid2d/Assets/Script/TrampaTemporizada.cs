using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class TrampaTemporizada : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float segundosActiva = 1.5f;
    [SerializeField, Min(0.1f)] private float segundosInactiva = 2f;
    [SerializeField, Min(0f)] private float retrasoInicial = 0f;
    [SerializeField] private Color colorActiva = Color.red;
    [SerializeField] private Color colorInactiva = new Color(1f, 1f, 1f, 0.35f);

    private SpriteRenderer[] sprites;
    private bool activa;
    private float siguienteCambio;

    private void Awake()
    {
        sprites = GetComponentsInChildren<SpriteRenderer>();
    }

    private void Start()
    {
        activa = false;
        Pintar();
        siguienteCambio = Time.time + retrasoInicial + segundosInactiva;
    }

    private void Update()
    {
        if (Time.time < siguienteCambio) return;

        activa = !activa;
        Pintar();
        siguienteCambio = Time.time + (activa ? segundosActiva : segundosInactiva);
    }

    private void Pintar()
    {
        foreach (SpriteRenderer s in sprites)
            s.color = activa ? colorActiva : colorInactiva;
    }

    private void OnTriggerStay2D(Collider2D otro)
    {
        if (!activa || !otro.CompareTag("Player")) return;
        if (otro.TryGetComponent(out MovimientoJugador jugador))
            jugador.QuitarVida();
    }
}
