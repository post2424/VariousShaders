using System;
using Data.config;
using Player.MovementControllers;
using UnityEngine;

namespace Player{
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(Collider))]
    public class PlayerManager : MonoBehaviour
    {
        [SerializeField] public PlayerData data;
        public Action<PlayerState> StateChanged;
        EffectsManager _effectsManager;
        
        void Awake()
        {
            //Locomotion
            _firstPersonController = new FirstPerson(transform);
            _grounded = new Grounded(transform,data);
            _swimming = new Swimming(transform,data);
            _effectsManager = new EffectsManager();

        }
        void OnEnable()
        {
            //Locomotion management
            _firstPersonController.Enable();
            
            State = data.state;
        }
        void OnDisable()
        {
            //Locomotion management
            _firstPersonController.Disable();
            _swimming.Disable();
            _grounded.Disable();
            
            //Item management
        } 
        
        #region LocomotionManagement
        FirstPerson _firstPersonController;
        Grounded _grounded;
        Swimming _swimming;

        Locomotion _currentLocomotion;

        public PlayerState State{
            get => data.state;
            set {
                _currentLocomotion?.Disable();
                _currentLocomotion = value == PlayerState.Grounded ?  _grounded : _swimming;
                StateChanged?.Invoke(value);
                _currentLocomotion.Enable();
                data.state = value;
            }
        }
        void OnDrawGizmosSelected() => _currentLocomotion?.OnDrawGizmosSelected();
        void FixedUpdate() => _currentLocomotion.FixedUpdate();
        #endregion
    }
    
}
