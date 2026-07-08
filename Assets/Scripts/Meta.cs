using UnityEngine;

public class Meta : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        Vida v = other.GetComponentInParent<Vida>();
        if (v == null || !v.esJugador) return;

        if (GameManager.Instancia != null) GameManager.Instancia.IntentarVictoria();
    }
}
