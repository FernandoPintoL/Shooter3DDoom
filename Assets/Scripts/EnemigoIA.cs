using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemigoIA : MonoBehaviour
{
    public Transform ojos;
    public float rangoAtaque = 12f;
    public float cadencia = 1.2f;
    public int dano = 1;
    public LayerMask capaObstaculos = ~0;
    public AudioClip sonidoDisparo;

    private NavMeshAgent agente;
    private AudioSource fuente;
    private Transform jugador;
    private Vida vidaJugador;
    private float proximoDisparo = 0f;

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
        fuente = GetComponent<AudioSource>();
        if (ojos == null) ojos = transform;

        GameObject go = GameObject.FindGameObjectWithTag("Player");
        if (go != null)
        {
            jugador = go.transform;
            vidaJugador = go.GetComponentInChildren<Vida>();
        }

        if (GameManager.Instancia != null) GameManager.Instancia.RegistrarEnemigo();
    }

    void Update()
    {
        if (jugador == null) return;

        float distancia = Vector3.Distance(transform.position, jugador.position);
        bool tieneLineaDeVision = TieneLineaDeVision();

        if (distancia <= rangoAtaque && tieneLineaDeVision)
        {
            agente.isStopped = true;
            MirarAlJugador();

            if (Time.time >= proximoDisparo)
            {
                proximoDisparo = Time.time + cadencia;
                Disparar();
            }
        }
        else
        {
            agente.isStopped = false;
            agente.SetDestination(jugador.position);
        }
    }

    bool TieneLineaDeVision()
    {
        Vector3 origen = ojos.position;
        Vector3 direccion = jugador.position - origen;
        if (Physics.Raycast(origen, direccion.normalized, out RaycastHit hit, direccion.magnitude, capaObstaculos))
        {
            Vida v = hit.collider.GetComponentInParent<Vida>();
            return v != null && v.esJugador;
        }
        return false;
    }

    void MirarAlJugador()
    {
        Vector3 direccion = jugador.position - transform.position;
        direccion.y = 0;
        if (direccion.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(direccion);
    }

    void Disparar()
    {
        if (sonidoDisparo != null && fuente != null) fuente.PlayOneShot(sonidoDisparo);
        if (vidaJugador != null) vidaJugador.RecibirDano(dano);
    }
}
