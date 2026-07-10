using UnityEngine;
using UnityEngine.UI;

public class Vida : MonoBehaviour
{

    public int vidaMax = 3;
    public bool esJugador = false;
    public AudioClip sonidoDano;
    public DamageFlash flashDano;
    public Text vidaTexto;
    private int vidaActual;
    private AudioSource fuente;

    void Start()
    {
        vidaActual = vidaMax;
        fuente = GetComponent<AudioSource>();
        ActualizarTextoVida();
    }

    public void RecibirDano(int cantidad)
    {
        vidaActual -= cantidad;
        ActualizarTextoVida();

        if (sonidoDano != null && fuente != null) fuente.PlayOneShot(sonidoDano);
        if (esJugador && flashDano != null) flashDano.Flash();

        if (vidaActual <= 0) Morir();
    }

    public void Curar(int cantidad)
    {
        vidaActual = Mathf.Min(vidaActual + cantidad, vidaMax);
        ActualizarTextoVida();
    }

    void ActualizarTextoVida()
    {
        if (vidaTexto != null) vidaTexto.text = "Vida: " + vidaActual + " / " + vidaMax;
    }

    void Morir()
    {
        if (esJugador)
        {
            PrimeraPersona movimiento = GetComponent<PrimeraPersona>();
            if (movimiento != null) movimiento.enabled = false;
            Disparar disparo = GetComponent<Disparar>();
            if (disparo != null) disparo.enabled = false;

            if (GameManager.Instancia != null) GameManager.Instancia.JugadorMurio();
        }
        else
        {
            if (GameManager.Instancia != null) GameManager.Instancia.EnemigoMuerto();
            Destroy(gameObject);
        }
    }

    public int VidaActual()
    {
        return vidaActual;
    }

    public int VidaMaxima()
    {
        return vidaMax;
    }
}
