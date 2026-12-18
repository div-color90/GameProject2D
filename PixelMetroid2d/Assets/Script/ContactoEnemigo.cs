using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class ContactoEnemigo : MonoBehaviour
{
    [SerializeField] private bool sePuedePisar = true;
    [SerializeField] private float fuerzaRebote = 8f;

    private Collider2D miCollider;

    private void Awake()
    {
        miCollider = GetComponent<Collider2D>();
    }

    private void OnCollisionEnter2D(Collision2D colision)
    {
        if (!colision.gameObject.CompareTag("Player")) return;
        if (!colision.gameObject.TryGetComponent(out MovimientoJugador jugador)) return;

       
        bool desdeArriba = colision.collider.bounds.min.y > miCollider.bounds.center.y;

        if (sePuedePisar && desdeArriba)
        {
            jugador.Rebotar(fuerzaRebote);
            Destroy(gameObject);
        }
        else
        {
            Debug.Log("Daño de enemigo: " + gameObject.name, gameObject);   // TEMPORAL
            jugador.QuitarVida();
        }
    }
}