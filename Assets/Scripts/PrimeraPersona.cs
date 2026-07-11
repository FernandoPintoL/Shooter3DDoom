using UnityEngine;

public class PrimeraPersona : MonoBehaviour
{
    
    public float velocidad = 5f;
    public float sensibilidad = 2f;
    public float gravedad = -9.81f;
    public float alturaSalto = 1.5f;
    public KeyCode teclaSalto = KeyCode.Space;

    public float alturaAgachado = 1f;
    public float velocidadAgachado = 2.5f;
    public float velocidadTransicionAgache = 8f;
    public KeyCode teclaAgacharse = KeyCode.LeftControl;

    public Transform camara;

    private CharacterController cc;
    private float pitch = 0f;
    private Vector3 velY;

    private float alturaNormal;
    private float alturaCamaraNormal;
    private bool agachado = false;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;

        alturaNormal = cc.height;
        alturaCamaraNormal = camara.localPosition.y;
    }

    void Update()
    {
        //Mirar con el raton
        float mx = Input.GetAxis("Mouse X") * sensibilidad;
        float my = Input.GetAxis("Mouse Y") * sensibilidad;
        transform.Rotate(0, mx, 0); // girar el cuerpo
        pitch = Mathf.Clamp(pitch - my, -80f, 80f); // mirar arriba y abajo
        camara.localEulerAngles = new Vector3(pitch, 0, 0);

        ActualizarAgache();

        // Caminar (WASD o Flechas)
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        float velocidadActual = agachado ? velocidadAgachado : velocidad;
        Vector3 mov = (transform.right * h + transform.forward * v).normalized * velocidadActual;

        // Gravedad y salto
        if (cc.isGrounded)
        {
            if (velY.y < 0) velY.y = -2f;
            if (!agachado && Input.GetKeyDown(teclaSalto)) velY.y = Mathf.Sqrt(alturaSalto * -2f * gravedad);
        }
        velY.y += gravedad * Time.deltaTime;

        cc.Move((mov + velY) * Time.deltaTime);

    }

    void ActualizarAgache()
    {
        // No nos paramos si hay techo bloqueando justo encima de la cabeza actual
        Vector3 origenTecho = transform.position + Vector3.up * (cc.center.y + cc.height / 2f);
        bool techoLibre = !Physics.Raycast(origenTecho, Vector3.up, alturaNormal - cc.height + 0.05f);

        bool teclaPresionada = Input.GetKey(teclaAgacharse);
        agachado = teclaPresionada || (agachado && !techoLibre);

        // Achicar la capsula manteniendo los pies pegados al piso
        float alturaObjetivo = agachado ? alturaAgachado : alturaNormal;
        cc.height = Mathf.Lerp(cc.height, alturaObjetivo, Time.deltaTime * velocidadTransicionAgache);
        cc.center = new Vector3(0, (cc.height - alturaNormal) / 2f, 0);

        // Bajar la camara la misma cantidad que se achico la capsula
        float camaraYObjetivo = alturaCamaraNormal - (alturaNormal - cc.height);
        Vector3 posCamara = camara.localPosition;
        posCamara.y = Mathf.Lerp(posCamara.y, camaraYObjetivo, Time.deltaTime * velocidadTransicionAgache);
        camara.localPosition = posCamara;
    }
}
