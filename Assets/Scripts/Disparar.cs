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

        Ray ray = camara.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, alcance))
        {
            Vida v = hit.collider.GetComponentInParent<Vida>();
            if (v != null) v.RecibirDano(dano);
        }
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
