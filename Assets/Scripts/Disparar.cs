using UnityEngine;
using UnityEngine.UI;

public class Disparar : MonoBehaviour
{
    public Camera camara;
    public int dano = 2;
    public float alcance = 100f;
    public float cadencia = 0.5f;
    public AudioClip sonidoDisparo;
    public GameObject muzzle;

    public int municionMax = 8;
    public float tiempoRecarga = 1.5f;
    public KeyCode teclaRecarga = KeyCode.R;
    public Text municionTexto;

    private AudioSource fuente;
    private float proximo = 0f;
    private int municionActual;
    private bool recargando = false;

    void Start()
    {
        fuente = GetComponent<AudioSource>();
        if (muzzle != null) muzzle.SetActive(false);
        municionActual = municionMax;
        ActualizarTextoMunicion();
    }

    void Update()
    {
        if (Input.GetKeyDown(teclaRecarga) && !recargando && municionActual < municionMax)
        {
            StartCoroutine(Recargar());
        }

        if (Input.GetMouseButtonDown(0) && Time.time >= proximo && !recargando && municionActual > 0)
        {
           proximo = Time.time + cadencia;
           Disparo();
        }
    }

    System.Collections.IEnumerator Recargar()
    {
        recargando = true;
        if (municionTexto != null) municionTexto.text = "Recargando...";
        yield return new WaitForSeconds(tiempoRecarga);
        municionActual = municionMax;
        recargando = false;
        ActualizarTextoMunicion();
    }

    void Disparo()
    {
        municionActual--;
        ActualizarTextoMunicion();

        if (sonidoDisparo != null) fuente.PlayOneShot(sonidoDisparo);
        if (muzzle != null)
        {
            muzzle.SetActive(true);
            Invoke(nameof(ApagarMuzzle), 0.05f);
        }

        Vida objetivo = BuscarObjetivo();
        if (objetivo != null) objetivo.RecibirDano(dano);
    }

    Vida BuscarObjetivo()
    {
        // A quemarropa el Raycast falla: no detecta un collider si el rayo nace dentro de el.
        // Por eso primero revisamos si hay un enemigo pegado a la camara con un OverlapSphere.
        Collider[] cercanos = Physics.OverlapSphere(camara.transform.position, 0.5f);
        foreach (Collider col in cercanos)
        {
            Vida v = col.GetComponentInParent<Vida>();
            if (v != null && !v.esJugador) return v;
        }

        Ray ray = camara.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, alcance))
        {
            return hit.collider.GetComponentInParent<Vida>();
        }
        return null;
    }

    void ApagarMuzzle()
    {
        if (muzzle != null)
        {
            muzzle.SetActive(false);
        }
    }

    void ActualizarTextoMunicion()
    {
        if (municionTexto != null) municionTexto.text = "Municion: " + municionActual + " / " + municionMax;
    }
}
