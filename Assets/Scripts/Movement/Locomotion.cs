using Data;
using Data.config;
using UnityEngine;

namespace Player.MovementControllers
{
    public abstract class Locomotion
    {
        protected readonly Rigidbody Rb;
        protected readonly Transform Transform;
        protected PlayerData Data;
        protected Locomotion(Transform transform,PlayerData data)
        {
            Transform = transform;
            Rb = Transform.GetComponent<Rigidbody>();
            if (!Rb) Debug.LogError("Locomotion subject has no rigidbody");
            Data = data;
        }

        public abstract void Enable();
        public abstract void Disable();
        public abstract void FixedUpdate();

        public virtual void OnDrawGizmosSelected(){}
    }
}