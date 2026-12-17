using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Puerta : MonoBehaviour
{
    [SerializeField] private bool empiezaAbierta = false;

    private Collider2D colisionador;
    private SpriteRenderer[] sprites;
    private bool abierta;

    private void Awake()
    {
        colisionador = GetComponent<Collider2D>();
        sprites = GetComponentsInChildren<SpriteRenderer>();
    }

    private void Start()
    {
        Aplicar(empiezaAbierta);
    }

    public void Alternar()
    {
        Aplicar(!abierta);
    }

    private void Aplicar(bool estadoAbierta)
    {
        abierta = estadoAbierta;
        colisionador.enabled = !abierta;
        foreach (SpriteRenderer s in sprites)
            s.enabled = !abierta;
    }
}
