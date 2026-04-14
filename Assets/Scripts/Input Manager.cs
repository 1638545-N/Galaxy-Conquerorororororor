using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    
        public static Vector2 Movement; // variable is not tied to a specific instance of this script and can be called by using InputManager.Movement//
        
        private PlayerInput _playerInput;
        private InputAction _moveAction;


    private void Awake()
        {
            _playerInput = GetComponent<PlayerInput>();

            _moveAction = _playerInput.actions["Move"];
        }
         

    
    private void Update()
    {
        Movement = _moveAction.ReadValue<Vector2>();
    }
}
