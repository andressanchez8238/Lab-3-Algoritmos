using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public InputSystem_Actions inputs;
    private CharacterController controller;
    public bool canMove = false;
    public PlayerAction accion;
    private void Awake()
    {
        inputs = new();
        controller = GetComponent<CharacterController>();
    }
    private void OnEnable()
    {
        inputs.Enable();

        inputs.Player.Move.performed += ctx => OnMove(ctx.ReadValue<Vector2>());
    }

    void Start()
    {
        
    }

    void Update()
    {
        
    }
    private void OnMove(Vector2 input)
    {
        if (!canMove)
        {
            return;
        }
        Vector3 move = new Vector3(input.x, 0, input.y);
        controller.Move(move);
        canMove = false;
    }
}
