using UnityEngine;
using UnityEngine.InputSystem;

public class ControladorLuces : MonoBehaviour
{
    [Header("Luces")]
    public Light[] lucesDelSalon;

    [Header("Interfaz (UI)")]
    public GameObject canvasFlotante;

    [Header("Controles")]
    public InputActionReference accionInteractuar; // ← Cambio aquí

    private bool estanEncendidas = true;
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
    }

    private void Update()
    {
        if (jugadorEnZona && accionInteractuar.action.WasPressedThisFrame()) // ← Cambio aquí
        {
            AlternarLuces();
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

    public void AlternarLuces()
    {
        estanEncendidas = !estanEncendidas;

        foreach (Light luz in lucesDelSalon)
        {
            if (luz != null) 
                luz.enabled = estanEncendidas;
        }
    }
}