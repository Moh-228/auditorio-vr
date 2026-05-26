using UnityEngine;
using UnityEngine.InputSystem;

public class ControladorPuerta : MonoBehaviour
{
    [Header("Puerta")]
    public Animator animadorPuerta;

    [Header("Interfaz (UI)")]
    public GameObject canvasFlotante;

    [Header("Controles")]
    public InputActionReference accionInteractuar; // ← Cambio aquí

    [Header("Sonido")]
    public AudioSource fuenteSonido;
    public AudioClip sonidoAbrir;
    public AudioClip sonidoCerrar;

    private bool estaAbierta = false;
    private bool jugadorEnZona = false;

    private void OnEnable()
    {
        accionInteractuar?.action.Enable(); // ← Cambio aquí
    }

    private void OnDisable()
    {
        accionInteractuar?.action.Disable(); // ← Cambio aquí
    }

    private void Start()
    {
        if (canvasFlotante != null)
            canvasFlotante.SetActive(false);

        if (fuenteSonido == null)
            fuenteSonido = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (jugadorEnZona && accionInteractuar.action.WasPressedThisFrame()) // ← Cambio aquí
        {
            AlternarPuerta();
        }
    }

    private void OnTriggerEnter(Collider otro)
    {
        if (otro.CompareTag("Player"))
        {
            jugadorEnZona = true;
            if (canvasFlotante != null)
                canvasFlotante.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider otro)
    {
        if (otro.CompareTag("Player"))
        {
            jugadorEnZona = false;
            if (canvasFlotante != null)
                canvasFlotante.SetActive(false);
        }
    }

    public void AlternarPuerta()
    {
        estaAbierta = !estaAbierta;

        if (animadorPuerta != null)
            animadorPuerta.SetBool("estaAbierta", estaAbierta);

        ReproducirSonido();
    }

    private void ReproducirSonido()
    {
        if (fuenteSonido == null) return;

        AudioClip clip = estaAbierta ? sonidoAbrir : sonidoCerrar;

        if (clip != null)
        {
            fuenteSonido.Stop();
            fuenteSonido.clip = clip;
            fuenteSonido.Play();
        }
    }
}