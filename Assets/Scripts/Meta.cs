using UnityEngine;

public class Meta : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        Vida v = other.GetComponentInParent<Vida>();
        if (v == null || !v.esJugador) return;

        if (GameManager.Instancia != null) GameManager.Instancia.IntentarVictoria();
    }

    void OnDrawGizmos()
    {
        Gizmos.color = new Color(1f, 0.9f, 0f, 0.5f);
        BoxCollider col = GetComponent<BoxCollider>();
        Vector3 size = col != null ? col.size : Vector3.one;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(col != null ? col.center : Vector3.zero, size);
    }
}
