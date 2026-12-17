using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class SimpleMovement : MonoBehaviour
{
    [SerializeField] private InputActionReference move;
    [SerializeField] private InputActionReference jump;
    public float Speed;
    private float Move;
    [SerializeField] private float force = 5;

    [SerializeField] Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

	private void OnEnable()
	{
        move.action.performed += SetMove;
        move.action.canceled += SetMove;
        jump.action.performed += Jump;
        move.action.Enable();
        jump.action.Enable();
	}

	private void SetMove(InputAction.CallbackContext context)
	{
		Move = context.ReadValue<Vector2>().x;
	}

	private void OnDisable()
	{
		jump.action.Disable();
		move.action.Disable();
		move.action.performed -= SetMove;
		move.action.canceled -= SetMove;
		jump.action.performed -= Jump;
	}

    private void Jump(InputAction.CallbackContext context)
    {
        rb.AddForce(Vector2.up * force, ForceMode2D.Impulse);
    }

	void Update()
    {
        float desiredSpeed = Move * Speed;
        float difference = desiredSpeed - rb.linearVelocityX; 

		 rb.AddForce(new Vector2(difference, 0));
    }
}
