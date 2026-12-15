using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class PlataformaIntermitente : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float segundosVisible = 2f;
    [SerializeField, Min(0.1f)] private float segundosOculta = 1.5f;
    [SerializeField, Min(0f)] private float retrasoInicial = 0f;   // para desincronizar varias plataformas
    [SerializeField] private bool empiezaVisible = true;

    private Collider2D colisionador;
    private Renderer[] renderizadores;
    private bool visible;
    private float siguienteCambio;

    private void Awake()
    {
        colisionador = GetComponent<Collider2D>();
        renderizadores = GetComponentsInChildren<Renderer>();
    }

    private void Start()
    {
        visible = empiezaVisible;
        Aplicar(visible);
        siguienteCambio = Time.time + retrasoInicial + (visible ? segundosVisible : segundosOculta);
    }

    private void Update()
    {
        if (Time.time < siguienteCambio) return;

        visible = !visible;
        Aplicar(visible);
        siguienteCambio = Time.time + (visible ? segundosVisible : segundosOculta);
    }

    private void Aplicar(bool estado)
    {
        colisionador.enabled = estado;
        foreach (Renderer r in renderizadores)
            r.enabled = estado;
    }
}