using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class Arma
{
    public string nombre = "Arma";
    public int dano = 2;
    public float alcance = 100f;
    public float cadencia = 0.5f;
    public int municionMax = 8;
    public float tiempoRecarga = 1f;
    public AudioClip sonidoDisparo;
    public Sprite spriteArma;
    public Color colorArma = Color.white;

    [HideInInspector] public int municionActual;
}

public class Disparar : MonoBehaviour
{
    public Camera camara;
    public GameObject muzzle;

    public Arma[] armas;
    public KeyCode teclaCambiarArma = KeyCode.Q;
    public KeyCode teclaRecarga = KeyCode.R;
    public Text municionTexto;
    public Image imagenArma;

    private AudioSource fuente;
    private float proximo = 0f;
    private bool recargando = false;
    private int indiceArma = 0;

    Arma ArmaActual => armas[indiceArma];

    void Start()
    {
        fuente = GetComponent<AudioSource>();
        if (muzzle != null) muzzle.SetActive(false);

        foreach (Arma arma in armas) arma.municionActual = arma.municionMax;

        ActualizarArmaEnPantalla();
        ActualizarTextoMunicion();
    }

    void Update()
    {
        if (armas == null || armas.Length == 0) return;

        if (Input.GetKeyDown(teclaCambiarArma) && armas.Length > 1 && !recargando)
        {
            CambiarArma();
        }

        if (Input.GetKeyDown(teclaRecarga) && !recargando && ArmaActual.municionActual < ArmaActual.municionMax)
        {
            StartCoroutine(Recargar());
        }

        if (Input.GetMouseButtonDown(0) && Time.time >= proximo && !recargando && ArmaActual.municionActual > 0)
        {
            proximo = Time.time + ArmaActual.cadencia;
            Disparo();
        }
    }

    void CambiarArma()
    {
        indiceArma = (indiceArma + 1) % armas.Length;
        ActualizarArmaEnPantalla();
        ActualizarTextoMunicion();
    }

    void ActualizarArmaEnPantalla()
    {
        if (imagenArma == null) return;
        if (ArmaActual.spriteArma != null) imagenArma.sprite = ArmaActual.spriteArma;
        imagenArma.color = ArmaActual.colorArma;
    }

    System.Collections.IEnumerator Recargar()
    {
        recargando = true;
        if (municionTexto != null) municionTexto.text = "Recargando...";
        yield return new WaitForSeconds(ArmaActual.tiempoRecarga);
        ArmaActual.municionActual = ArmaActual.municionMax;
        recargando = false;
        ActualizarTextoMunicion();
    }

    void Disparo()
    {
        ArmaActual.municionActual--;
        ActualizarTextoMunicion();

        if (ArmaActual.sonidoDisparo != null) fuente.PlayOneShot(ArmaActual.sonidoDisparo);
        if (muzzle != null)
        {
            muzzle.SetActive(true);
            Invoke(nameof(ApagarMuzzle), 0.05f);
        }

        Vida objetivo = BuscarObjetivo();
        if (objetivo != null) objetivo.RecibirDano(ArmaActual.dano);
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
        if (Physics.Raycast(ray, out RaycastHit hit, ArmaActual.alcance))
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
        if (municionTexto != null) municionTexto.text = ArmaActual.nombre + ": " + ArmaActual.municionActual + " / " + ArmaActual.municionMax;
    }
}
