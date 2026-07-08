using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class DamageFlash : MonoBehaviour
{
    public float alphaMaximo = 0.35f;
    public float duracionFade = 0.4f;

    private Image imagen;
    private Coroutine flasheando;

    void Awake()
    {
        imagen = GetComponent<Image>();
        SetAlpha(0f);
    }

    public void Flash()
    {
        if (flasheando != null) StopCoroutine(flasheando);
        flasheando = StartCoroutine(FlashCoroutine());
    }

    IEnumerator FlashCoroutine()
    {
        SetAlpha(alphaMaximo);
        float t = 0f;
        while (t < duracionFade)
        {
            t += Time.deltaTime;
            SetAlpha(Mathf.Lerp(alphaMaximo, 0f, t / duracionFade));
            yield return null;
        }
        SetAlpha(0f);
        flasheando = null;
    }

    void SetAlpha(float a)
    {
        Color c = imagen.color;
        c.a = a;
        imagen.color = c;
    }
}
