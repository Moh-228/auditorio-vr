using UnityEngine;
using UnityEngine.InputSystem;

public class scriptMovements : MonoBehaviour
{
    [Header("Speed")]
    [SerializeField] float speed = 2.0f;
    [SerializeField] float mouseSensitivity = 100.0f;
    [SerializeField] float gravity = -9.81f;

    [Header("Inputs")]
    [SerializeField] InputActionReference movements;
    [SerializeField] InputActionReference mouse;

    [Header("Camera")]
    [SerializeField] Camera maincamera;

    [Header("Animación")]
    [SerializeField] Animator animador;
    [SerializeField] float suavizadoAnimacion = 0.1f;

    CharacterController characterController;
    float xAxis = 0f;
    float yAxis = 0f;

    Vector3 playerVelocity;
    bool isGrounded;

    // Para suavizar la transición de animaciones
    Vector2 velocidadActual;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();

        // Si no asignaste el Animator en el Inspector, lo busca automáticamente
        if (animador == null)
            animador = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        // --- SUELO ---
        isGrounded = characterController.isGrounded;
        if (isGrounded && playerVelocity.y < 0)
            playerVelocity.y = -2f;

        // --- CÁMARA ---
        Vector2 lookAt = mouse.action.ReadValue<Vector2>();
        if (lookAt != Vector2.zero)
        {
            float mouseX = lookAt.x * mouseSensitivity * Time.deltaTime;
            float mouseY = lookAt.y * mouseSensitivity * Time.deltaTime;

            yAxis += mouseY;
            yAxis = Mathf.Clamp(yAxis, -85f, 85f);

            xAxis += mouseX;
            xAxis = Mathf.Repeat(xAxis, 360f);

            maincamera.transform.localRotation = Quaternion.Euler(-yAxis, 0f, 0f);
            transform.rotation = Quaternion.Euler(0f, xAxis, 0f);
        }

        // --- MOVIMIENTO + ANIMACIÓN ---
        Vector2 direction = movements.action.ReadValue<Vector2>();

        // Suavizamos la transición para que no sea brusca
        velocidadActual = Vector2.MoveTowards(
            velocidadActual,
            direction,
            suavizadoAnimacion * Time.deltaTime * (1f / suavizadoAnimacion)
        );

        // Enviamos los valores al Blend Tree
        if (animador != null)
        {
            animador.SetFloat("velocidadX", velocidadActual.x);
            animador.SetFloat("velocidadY", velocidadActual.y);
            animador.SetBool("estaMoviendo", direction != Vector2.zero);
        }

        // Mover el personaje
        if (direction != Vector2.zero)
        {
            Vector3 moveDirection = transform.right * direction.x + transform.forward * direction.y;
            characterController.Move(moveDirection * speed * Time.deltaTime);
        }

        // --- GRAVEDAD ---
        playerVelocity.y += gravity * Time.deltaTime;
        characterController.Move(playerVelocity * Time.deltaTime);
    }

    private void OnEnable()
    {
        if (movements != null) movements.action.Enable();
        if (mouse != null) mouse.action.Enable();
    }

    private void OnDisable()
    {
        if (movements != null) movements.action.Disable();
        if (mouse != null) mouse.action.Disable();
    }
}