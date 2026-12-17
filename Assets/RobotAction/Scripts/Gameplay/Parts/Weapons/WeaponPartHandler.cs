using RobotAction.Core;
using RobotAction.Core.Audio;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace RobotAction.Gameplay.Parts.Weapons
{
    public class WeaponPartHandler : PartHandlerBase<IWeaponPart>, IWeaponPartHandler
    {
        public event Action<IWeaponPart> OnWeaponEquipped;
        public event Action OnWeaponStatusChanged;
        public event Action OnUnequipWeapon;

        public int RemainingUseCount => CurrentPart?.RemainingUseCount ?? default;
        public int MaxUseCount => CurrentPart?.MaxUseCount ?? default;
        public float AttackRange => CurrentPart?.AttackRange ?? default;
        public float AttackAngleCos => CurrentPart?.AttackAngleCos ?? default;
        public Vector3 AttackPointPosition => CurrentPart?.AttackPointPosition ?? Vector3.zero;
        public Vector3 AttackPointForward => CurrentPart?.AttackPointForward ?? Vector3.forward;

        [SerializeField] private float _weaponSearchRange;
        [SerializeField, Min(1)] private int _maxWeaponSearch;
        [SerializeField] private LayerMask _weaponSearchLayer;
        [SerializeField] private LayerMask _attackTargetLayer;

        protected Transform CurrentTarget { get; private set; }

        private Collider[] _detectedColliders;
        private List<IWeaponPart> _detectedWeaponParts;
        private IAudioService _audioService;

        private void Awake()
        {
            _detectedColliders = new Collider[_maxWeaponSearch];
            _detectedWeaponParts = new(_maxWeaponSearch);
        }

        private void Start()
        {
            IWeaponPart weapon = GetComponentInChildren<IWeaponPart>();

            if (weapon != null)
            {
                Equip(weapon);
                OnWeaponEquipped?.Invoke(weapon);
            }
        }

        private void OnDisable()
        {
            if(CurrentPart != null)
            {
                CurrentPart.OnWeaponStatusChanged -= HandleWeaponStatusChanged;
            }
        }

        public override void Equip(IWeaponPart weapon)
        {
            if (weapon == null || weapon == CurrentPart) return;

            base.Equip(weapon);

            CurrentPart.SetAttackTargetLayer(_attackTargetLayer);
            CurrentPart.SetAudioService(_audioService);

            CurrentPart.OnWeaponStatusChanged += HandleWeaponStatusChanged;

            OnWeaponStatusChanged?.Invoke();
        }

        public override void Unequip()
        {
            if (CurrentPart == null) return;

            CurrentPart.OnWeaponStatusChanged -= HandleWeaponStatusChanged;

            OnUnequipWeapon?.Invoke();

            base.Unequip();
        }

        public void SetTarget(Vector3 position)
        {
            CurrentPart?.SetTarget(position);
        }

        public void SetTarget(Transform target)
        {
            CurrentPart?.SetTarget(target);
        }

        public void ResetTarget()
        {
            CurrentPart?.ResetTarget();
        }

        public void Attack()
        {
            CurrentPart?.Attack();
        }

        private void HandleWeaponStatusChanged()
        {
            OnWeaponStatusChanged?.Invoke();
        }

        public bool TryPickUpProximityWeapon()
        {
            if (CurrentPart != null) return false;

            if (TrySearchWeapon())
            {
                //検知した武器パーツは近い順に並べてあるので0を指定することで最も近い武器パーツを拾えます
                Equip(_detectedWeaponParts[0]);
                OnWeaponEquipped?.Invoke(_detectedWeaponParts[0]);
                return true;
            }

            return false;
        }

        private bool TrySearchWeapon()
        {
            _detectedWeaponParts.Clear();

            int searchCount = Physics.OverlapSphereNonAlloc(
                transform.position,
                _weaponSearchRange,
                _detectedColliders,
                _weaponSearchLayer
            );

            SortDetectedCollidersByProximity(searchCount);

            //既に近い順で並んでいるため0から順番に武器かどうかを確かめる
            for (int i = 0; i < searchCount; i++)
            {
                if (_detectedColliders[i].TryGetComponent(out IWeaponPart part))
                {
                    if (part.Owner == null && part != CurrentPart)
                    {
                        _detectedWeaponParts.Add(part);
                    }
                }
            }

            return _detectedWeaponParts.Count > 0;
        }

        private void SortDetectedCollidersByProximity(int searchCount)
        {
            for (int i = 0; i < searchCount - 1; i++)
            {
                for (int j = i + 1; j < searchCount; j++)
                {
                    float distanceSqrI = (_detectedColliders[i].transform.position - transform.position).sqrMagnitude;
                    float distanceSqrJ = (_detectedColliders[j].transform.position - transform.position).sqrMagnitude;

                    if (distanceSqrJ < distanceSqrI)
                    {
                        var temp = _detectedColliders[i];
                        _detectedColliders[i] = _detectedColliders[j];
                        _detectedColliders[j] = temp;
                    }
                }
            }
        }

        public void SetAudioService(IAudioService audioService)
        {
            _audioService = audioService;
        }
    }
}
