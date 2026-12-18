using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Puerta : MonoBehaviour
{
    [SerializeField] private bool empiezaAbierta = false;
    [SerializeField] private SpriteRenderer dibujo;
    [SerializeField] private Sprite[] frames;   // de cerrada a abierta
    [SerializeField, Min(0.01f)] private float segundosPorFrame = 0.1f;

    private Collider2D colisionador;
    private bool abierta;
    private Coroutine animacion;

    private void Awake()
    {
        colisionador = GetComponent<Collider2D>();
        if (dibujo == null)
            dibujo = GetComponentInChildren<SpriteRenderer>();
    }

    private void Start()
    {
        Aplicar(empiezaAbierta, false);
    }

    public void Alternar()
    {
        Aplicar(!abierta, true);
    }

    private void Aplicar(bool estadoAbierta, bool animar)
    {
        abierta = estadoAbierta;
        colisionador.enabled = !abierta;

        if (dibujo == null) return;

        if (frames == null || frames.Length == 0)
        {
            dibujo.enabled = !abierta;   // sin frames: comportamiento antiguo
            return;
        }

        if (animacion != null) StopCoroutine(animacion);

        if (animar)
            animacion = StartCoroutine(Reproducir(estadoAbierta));
        else
            dibujo.sprite = frames[estadoAbierta ? frames.Length - 1 : 0];
    }

    private IEnumerator Reproducir(bool abriendo)
    {
        int inicio = abriendo ? 0 : frames.Length - 1;
        int paso = abriendo ? 1 : -1;

        for (int i = inicio; i >= 0 && i < frames.Length; i += paso)
        {
            dibujo.sprite = frames[i];
            yield return new WaitForSeconds(segundosPorFrame);
        }
    }
}