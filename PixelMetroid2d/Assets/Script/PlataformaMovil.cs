using System;
using UnityEngine;
using MinAttribute = UnityEngine.MinAttribute;


[RequireComponent(typeof(Rigidbody2D))]

public class PlataformaMovil : MonoBehaviour
{
    [SerializeField] private Transform puntoA;
    [SerializeField] private Transform puntoB;

    [SerializeField, Min(0f)] private float velocidad = 2f;

    private Rigidbody2D fisica;
    private bool haciaB = true;
    private float tolerancia = 0.01f;
    [SerializeField, Min(0f)] private float segundosParada = 1.5f;
    private float finParada;

    private void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();
    }

    public Vector2 Velocidad { get; private set; }



    // Start is called once before the first execution of Update after the MonoBehaviour is created. Se inicializa valores.validacion
    void Start()
    {
        if(puntoA == null || puntoB== null)
        {
            Debug.LogError("Asigna el puntoA y el puntoB a la plataforma", this);
            return;
        }
        //Punto origen de la plataforma.
        fisica.position = (Vector2)puntoA.position;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void FixedUpdate()
    {
        if (puntoA == null || puntoB == null) return;
        if (Time.time < finParada) return;   // esperando en una parada

        Vector2 destino = haciaB ? (Vector2)puntoB.position : (Vector2)puntoA.position;

        if (Vector2.Distance(fisica.position, destino) <= tolerancia)
        {
            haciaB = !haciaB;
            finParada = Time.time + segundosParada;
            return;
        }

        fisica.MovePosition(Vector2.MoveTowards(fisica.position, destino, velocidad * Time.fixedDeltaTime));
    }
    private void OnDrawGizmos()
    {
       if(puntoA != null && puntoB != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(puntoA.position, puntoB.position);
        }
    }
}
