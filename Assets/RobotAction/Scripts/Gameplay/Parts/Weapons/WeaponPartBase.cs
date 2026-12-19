using RobotAction.Core.Audio;
using System;
using UnityEngine;

namespace RobotAction.Gameplay.Parts.Weapons
{
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(Collider))]
    public abstract class WeaponPartBase : MonoBehaviour, IWeaponPart
    {
        public event Action OnWeaponStatusChanged;

        public Transform Owner { get; private set; }
        public IAudioService AudioService { get; private set; }
        public float AttackRange { get; protected set; }
        public int RemainingUseCount { get; protected set; }
        public abstract int MaxUseCount { get; }
        public abstract float AttackAngleCos { get; }
        protected abstract Transform AttackPoint { get; }//TODO: abstruct‰»
        public Vector3 AttackPointPosition => AttackPoint.position;
        public Vector3 AttackPointForward => AttackPoint.forward;

        //Œp³æ‚©‚ç‚ÌˆÓ}‚µ‚È‚¢’l‚Ì•ÏX‚ğ–h‚®‚½‚ßAŒp³æ‚ÌƒNƒ‰ƒX‚É‘Î‚µ‚Ä“Ç‚İæ‚èê—p‚Å•Û
        protected Transform CurrentTarget { get; private set; }
        protected LayerMask AttackTargetLayer { get; private set; }

        private Rigidbody _rigidbody;
        private Collider _collider;

        protected virtual void Awake()
        {
            TryGetComponent(out _rigidbody);
            TryGetComponent(out _collider);

            OnAwake();
        }

        protected virtual void OnAwake()
        {

        }

        public virtual void SetTarget(Vector3 target)
        {

        }

        public virtual void SetTarget(Transform target)
        {
            CurrentTarget = target;
        }

        public virtual void ResetTarget()
        {

        }

        public virtual void SetAudioService(IAudioService audioService)
        {
            AudioService = audioService;
        }

        public virtual void SetAttackTargetLayer(LayerMask layerMask)
        {
            AttackTargetLayer = layerMask;
        }

        public abstract void Attack();

        public virtual void Equip(Transform owner)
        {
            Owner = owner;
            _rigidbody.isKinematic = true;
            _collider.enabled = false;
            transform.SetParent(Owner);
            transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        }

        public virtual void Unequip()
        {
            Owner = null;
            _rigidbody.isKinematic = false;
            _collider.enabled = true;
            transform.SetParent(null);
        }

        protected void InvokeOnWeaponStatusChangedEvent()
        {
            OnWeaponStatusChanged?.Invoke();
        }

        protected void PlayShotSE(string audioId)
        {
            AudioService?.PlaySE(audioId);
        }
    }
}
