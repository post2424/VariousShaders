using UnityEngine.InputSystem;
using UnityEngine;

namespace Player.MovementControllers
{
    public class FirstPerson
    { 
        const float MaxVerticalLook = 60;
        
        readonly float _lookSensitivity;
        readonly Transform _camTransform;
        readonly Transform _playerTransform;
        readonly Transform _itemPivotTransform;
        
        Vector2 _lookDir;
        readonly InputAction _look;

        public FirstPerson(Transform playerTransform)
        {
            _playerTransform = playerTransform;
            _camTransform = _playerTransform.GetComponentInChildren<Camera>().transform;
            _itemPivotTransform = playerTransform.Find("ItemPivot")?.transform;
            _lookSensitivity = GlobalVariables.Instance.options.sensitivity;
            _look = GlobalVariables.Instance.Input.Player.Look;
            Enable();
        }

        public void Enable()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            _look.Enable();
            _look.performed += Look;
        }

        public void Disable()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            _look.performed -= Look;
            _look.Disable();
        }

        void Look(InputAction.CallbackContext context)
        {
            _lookDir += context.ReadValue<Vector2>() * _lookSensitivity;
            _lookDir.y = Mathf.Clamp(_lookDir.y, -MaxVerticalLook, MaxVerticalLook);
            _camTransform.localRotation = Quaternion.Euler(-_lookDir.y, 0, 0); //Vertical
            
            if (_itemPivotTransform) _itemPivotTransform.forward = _camTransform.forward;
            
            _playerTransform.localRotation = Quaternion.Euler(0, _lookDir.x, 0); //Horizontal
        }
    }
}