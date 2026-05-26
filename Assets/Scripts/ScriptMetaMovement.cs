using Oculus.Interaction;
using UnityEngine;
using UnityEngine.InputSystem;

public class scriptMovimientoVR : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform centerEyeAnchor;

    [Header("Inputs")]
    [SerializeField] private InputActionReference moveActionReference;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2.0f;

    [Header("Camera")]
    [SerializeField] private Camera mainCamera;

    [Header("Gravity")]
    [SerializeField] private float gravity = -9.81f;

    private CharacterController characterController;
    private Vector3 verticalVelocity;

    private InputAction MoveAction => moveActionReference != null 
        ? moveActionReference.action 
        : null;
    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }
    private void OnEnable()
    {
        MoveAction?.Enable();
    }

    private void OnDisable()
    {
        MoveAction?.Disable();
    }

    private void Update()
    {
        if (centerEyeAnchor == null)
        {
            Debug.LogWarning("Falta asignar el Center Eye Anchor del OVRCameraRig. ");
            return;
        }
        if (MoveAction == null)
        {
            Debug.LogWarning("Falta asignar la acción move del Input Actions Asset.");
            return;
        }
        UpdateCharacterControllerFromHead();
        MovePlayer();
        ApplyGravity();
    }

    private void MovePlayer()
    {
        Vector2 input = MoveAction.ReadValue<Vector2>();

        Vector3 forward = centerEyeAnchor.forward;
        forward.y = 0f;
        forward.Normalize();

        Vector3 right = centerEyeAnchor.right;
        right.y = 0f;
        right.Normalize();

        Vector3 moveDirection = forward * input.y + right * input.x;

        characterController.Move(moveDirection * moveSpeed * Time.deltaTime);
    }
    
    private void ApplyGravity()
    {
        if (characterController.isGrounded && verticalVelocity.y < 0f)
        {
            verticalVelocity.y = -1f;
        }
        
        verticalVelocity.y += gravity * Time.deltaTime;
        characterController.Move(verticalVelocity * Time.deltaTime);
        
    }

    private void UpdateCharacterControllerFromHead()
    {
        Vector3 localHeadPosition = centerEyeAnchor.localPosition;

        float height = Mathf.Clamp(localHeadPosition.y, 1.0f, 2.0f);

        characterController.height = height;

        characterController.center = new Vector3(
            localHeadPosition.x,
            height / 2f,
            localHeadPosition.z
            );
    }
}