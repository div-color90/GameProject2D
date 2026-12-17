using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Interruptor : MonoBehaviour
{
    [SerializeField] private Puerta puerta;
    [SerializeField] private bool soloUnaVez = true;
    [SerializeField] private Color colorActivado = Color.green;

    private bool usado;
    private SpriteRenderer sprite;

    private void Awake()
    {
        sprite = GetComponentInChildren<SpriteRenderer>();
        if (puerta == null)
            Debug.LogError("Asigna la puerta en el Interruptor", this);
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (puerta == null || !otro.CompareTag("Player")) return;
        if (soloUnaVez && usado) return;

        usado = true;
        puerta.Alternar();
        if (sprite != null) sprite.color = colorActivado;
    }
}
