using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public InputActionReference MoveAction;
    Vector2 direction = Vector2.zero;
    public float vitesse = 2f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void OnEnable()
    {
        MoveAction.action.performed += OnMoveAction;
        MoveAction.action.canceled += OnMoveActionCancel;
        MoveAction.action.Enable();
    }

    private void OnMoveActionCancel(InputAction.CallbackContext context)
    {
        direction = Vector2.zero;
    }

    private void OnMoveAction(InputAction.CallbackContext context)
    {
        direction = context.ReadValue<Vector2>();
    }

    private void OnDisable()
    {
        MoveAction.action.performed -= OnMoveAction;
        MoveAction.action.canceled -= OnMoveActionCancel;
        MoveAction.action.Disable();
    }


    // Update is called once per frame
    void Update()
    {
       transform.Translate(direction * vitesse * Time.deltaTime);

        
    }
}
