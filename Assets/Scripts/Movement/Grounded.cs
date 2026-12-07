using Data.config;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player.MovementControllers
{
    public class Grounded : Locomotion
    {
        //Multipliers needed because horizontalSpeed and verticalSpeed are balanced for swimming
        //This way increasing swimming speed also increases walking speed. 
        const float HorizontalSpeedMultiplier = 4;
        const float VerticalSpeedMultiplier = 0.4f;
        const float Gravity = 9.81f * 5;

        //Grounding properties
        const float GroundingRaycastLength = 0.2f;
        readonly Transform _raycastStartPositionObject;
        readonly LayerMask _groundingLayerMask;

        bool _isGrounded;

        //INPUT
        readonly InputAction _move;
        readonly InputAction _jump;

        public Grounded(Transform transform, PlayerData data) : base(transform,data)
        {
            _groundingLayerMask = ~(LayerMask.GetMask("Ignore Raycast") | LayerMask.GetMask("Player"));
            _raycastStartPositionObject = transform.Find("Grounding Raycast Start Position");
            _move = GlobalVariables.Instance.Input.Player.Move;
            _jump = GlobalVariables.Instance.Input.Player.Jump;
        }

        public override void Enable()
        {
            Rb.useGravity = true;
            Rb.angularDamping = 0.05f;
            _move.Enable();
            _jump.Enable();
            _jump.performed += Jump;
        }

        public override void Disable()
        {
            _move.Disable();
            _jump.performed -= Jump;
            _jump.Disable();
        }

        public override void FixedUpdate()
        {
            CheckGrounding();
            UpdateMovement();
        }

        void Jump(InputAction.CallbackContext context)
        {
            if (!_isGrounded) return;
            Rb.linearVelocity = new Vector3(Rb.linearVelocity.x, 0f, Rb.linearVelocity.z);
            Rb.AddForce(Vector3.up * Data.verticalSpeed * VerticalSpeedMultiplier, ForceMode.Impulse);
        }

        void UpdateMovement()
        {
            Vector2 moveDir = _move.ReadValue<Vector2>();
            Vector3 input = Transform.forward * moveDir.y + Transform.right * moveDir.x;
            input = Vector3.ClampMagnitude(input, 1f);
            Rb.AddForce(input * (Data.horizontalSpeed * HorizontalSpeedMultiplier), ForceMode.Acceleration);
            ApplyGravity();
        }
        
        void ApplyGravity()
        {
            Rb.AddForce(Vector3.down * Gravity, ForceMode.Acceleration);
        }

        void CheckGrounding()
        {
            Vector3 raycastStartPosition = _raycastStartPositionObject.transform.position;
            _isGrounded = (Physics.Raycast(raycastStartPosition, Vector3.down, out RaycastHit _,
                GroundingRaycastLength, _groundingLayerMask));
            Rb.linearDamping = _isGrounded ? 5f : 5f;
        }

        public override void OnDrawGizmosSelected()
        {
            if (_raycastStartPositionObject == null) return;
            Vector3 raycastStartPosition = _raycastStartPositionObject.position;
            Vector3 direction = Transform.TransformDirection(Vector3.down);
            Gizmos.DrawLine(raycastStartPosition, raycastStartPosition + direction * GroundingRaycastLength);
            if (Physics.Raycast(raycastStartPosition, direction, out RaycastHit hit, GroundingRaycastLength,
                    _groundingLayerMask))
            {
                Gizmos.color = Color.green;
                Gizmos.DrawSphere(hit.point, 0.05f);
            }
            else
            {
                Gizmos.color = Color.red;
            }
        }
    }
}