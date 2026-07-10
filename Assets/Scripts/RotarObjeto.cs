using UnityEngine;

public class RotarObjeto : MonoBehaviour
{
    public float velocidad = 90f;

    void Update()
    {
        transform.Rotate(Vector3.up, velocidad * Time.deltaTime);
    }
}
