using UnityEngine;

public class EnemigoSpawner : MonoBehaviour
{
    public GameObject prefabEnemigo;
    public Transform[] puntosSpawn;

    void Start()
    {
        foreach (Transform punto in puntosSpawn)
        {
            Instantiate(prefabEnemigo, punto.position, punto.rotation);
        }
    }
}
