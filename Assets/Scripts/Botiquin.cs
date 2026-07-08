using UnityEngine;

public class Botiquin : MonoBehaviour
{
    public int curacion = 2;
    public AudioClip sonidoCuracion;

    void OnTriggerEnter(Collider other)
    {
        Vida v = other.GetComponentInParent<Vida>();
        if (v == null || !v.esJugador) return;

        v.Curar(curacion);
        if (sonidoCuracion != null) AudioSource.PlayClipAtPoint(sonidoCuracion, transform.position);
        Destroy(gameObject);
    }
}
