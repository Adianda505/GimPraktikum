using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PlayerInput))]

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    private Rigidbody2D body;
    protected Vector2 currentInput;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        body.linearVelocity = moveSpeed * currentInput * Time.fixedDeltaTime;
    }

    private void OnMove(InputValue value)
    {
        currentInput = value.Get<Vector2>();
    }
    
}