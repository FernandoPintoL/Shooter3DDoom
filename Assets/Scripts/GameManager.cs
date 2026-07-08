using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instancia;

    public Text enemigosTexto;
    public GameObject panelGameOver;
    public GameObject panelVictoria;
    public AudioClip sonidoVictoria;

    private int enemigosVivos = 0;

    void Awake()
    {
        Instancia = this;
    }

    void Start()
    {
        ActualizarTextoEnemigos();
        if (panelGameOver != null) panelGameOver.SetActive(false);
        if (panelVictoria != null) panelVictoria.SetActive(false);
    }

    public void RegistrarEnemigo()
    {
        enemigosVivos++;
        ActualizarTextoEnemigos();
    }

    public void EnemigoMuerto()
    {
        enemigosVivos--;
        if (enemigosVivos < 0) enemigosVivos = 0;
        ActualizarTextoEnemigos();
    }

    void ActualizarTextoEnemigos()
    {
        if (enemigosTexto != null) enemigosTexto.text = "Enemigos restantes: " + enemigosVivos;
    }

    public void IntentarVictoria()
    {
        if (enemigosVivos <= 0) MostrarVictoria();
    }

    void MostrarVictoria()
    {
        if (panelVictoria != null) panelVictoria.SetActive(true);
        if (sonidoVictoria != null) AudioSource.PlayClipAtPoint(sonidoVictoria, Camera.main.transform.position);

        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        if (jugador != null)
        {
            if (jugador.TryGetComponent(out PrimeraPersona movimiento)) movimiento.enabled = false;
            if (jugador.TryGetComponent(out Disparar disparo)) disparo.enabled = false;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }

    public void JugadorMurio()
    {
        if (panelGameOver != null) panelGameOver.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }

    public void ReintentarNivel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
