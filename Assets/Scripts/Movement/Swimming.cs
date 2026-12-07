using Data.config;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player.MovementControllers{
    public class Swimming : Locomotion
    {
        const float LinearDamping = 3;
        const float AngularDamping = 4;

        readonly Transform _camTransform;

        readonly InputAction _swim;
        readonly InputAction _verticalSwim;
        const float LookDirVertical = 0.1f; // How much looking up or down makes you move in that direction

        public Swimming(Transform transform, PlayerData data) : base(transform,data)
        {
            _swim = GlobalVariables.Instance.Input.Player.Move;
            _verticalSwim = GlobalVariables.Instance.Input.Player.SwimVertical;
            _camTransform = transform.GetComponentInChildren<Camera>().transform;
        }

        public override void Enable(){
            Rb.useGravity = false;
            Rb.angularDamping = AngularDamping;
            Rb.linearDamping = LinearDamping;

            _swim.Enable();
            _verticalSwim.Enable();
        }
        
        public override void Disable(){
            _swim.Disable();
            _verticalSwim.Disable();
        }

        public override void FixedUpdate()
        {
            Vector2 swimInput = _swim.ReadValue<Vector2>();
            float verticalInput = _verticalSwim.ReadValue<Vector2>().y;
            Vector3 camForward = _camTransform.forward;
            Vector3 camRight   = _camTransform.right;
            
            Vector3 horizontalMove =
                (camForward * swimInput.y + camRight * swimInput.x).normalized;
            horizontalMove = Vector3.ClampMagnitude(horizontalMove, 1f) * Data.horizontalSpeed;
            horizontalMove.y *= LookDirVertical;
            
            Vector3 verticalMove = Vector3.up * (verticalInput * Data.horizontalSpeed);
            Vector3 totalMove = horizontalMove + verticalMove;
            
            totalMove.y = Mathf.Clamp(totalMove.y, -Data.verticalSpeed, Data.verticalSpeed);
            Rb.AddForce(totalMove, ForceMode.Acceleration);
        }
    }
}
