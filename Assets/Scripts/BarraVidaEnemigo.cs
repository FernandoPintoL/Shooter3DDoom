using UnityEngine;
using UnityEngine.UI;

public class BarraVidaEnemigo : MonoBehaviour
{
    public Vida vida;
    public Image relleno;

    private Transform camara;

    void Start()
    {
        if (Camera.main != null) camara = Camera.main.transform;
    }

    void Update()
    {
        if (vida != null && relleno != null)
            relleno.fillAmount = (float)vida.VidaActual() / vida.VidaMaxima();

        if (camara != null)
            transform.rotation = camara.rotation * Quaternion.Euler(0f, 180f, 0f);
    }
}
