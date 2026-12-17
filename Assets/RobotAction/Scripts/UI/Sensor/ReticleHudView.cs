using RobotAction.Core;
using RobotAction.Core.Sensor;
using UnityEngine;
using UnityEngine.UI;

namespace RobotAction.UI.Sensor
{
    public sealed class ReticleHudView : MonoBehaviour
    {
        private readonly Vector3 OffScreenPosition = new Vector3(-9999f, -9999f, -9999f);

        private sealed class WeaponReticleSlot
        {
            public Image Reticle;
            public RectTransform Rect;
            public IWeaponPartHandler OwnerHandler;
            public Vector3 DampVelocity;

            public WeaponReticleSlot(Image reticle, IWeaponPartHandler ownerHandler)
            {
                Reticle = reticle;
                Rect = reticle.rectTransform;
                OwnerHandler = ownerHandler;
                DampVelocity = Vector3.zero;
            }
        }

        [SerializeField] private RectTransform _lockOnReticle;
        [SerializeField] private Image _targetHealthBar;
        [SerializeField] private Image _rightWeaponReticle;
        [SerializeField] private Image _leftWeaponReticle;
        [SerializeField] private Camera _camera;
        //左右の武器で射程圏内時のレティクルの色に違いを持たせる予定はないためひとつのみ
        [SerializeField] private Color _weaponInRangeReticleColor;
        [SerializeField] private float _reticleSmoothDamp;
        [SerializeField, Range(0, 1)] private float _weaponInRangeDirectionThreshold;

        // ImageのfillAmount操作と毎フレームの座標更新を両立し、ネイティブ層へのアクセス負荷軽減のためのキャッシュ
        private RectTransform _targetHealthBarRect;
        private WeaponReticleSlot _rightWeaponReticleSlot;
        private WeaponReticleSlot _leftWeaponReticleSlot;
        private IAutoLockSensorStatus _autoLockSensorStatus;
        private Vector3 _dampVelocity;
        private Vector3 _targetHealthBarDampVelocity;
        //左右の武器でデフォルトの色に違いを持たせる予定はないためひとつのみ
        private Color _defaultWeaponReticleColor;
        private bool _isInitialized;

        private void Awake()
        {
            _targetHealthBarRect = _targetHealthBar.rectTransform;
            //左右の武器でデフォルトの色に違いを持たせる予定はないためどちらか片方の初期状態をキャッシュ
            _defaultWeaponReticleColor = _rightWeaponReticle.color;
        }

        private void LateUpdate()
        {
            if (!_isInitialized) return;

            bool hasLockOn = _autoLockSensorStatus.IsActive && _autoLockSensorStatus.HasLockOnTarget;
            Vector3 lockOnWorldPos = default;
            Vector3 lockonScreenPos = OffScreenPosition;
            bool isLockOnVisible = false;

            if (hasLockOn)
            {
                lockOnWorldPos = _autoLockSensorStatus.CurrentLockOnPosition;
                lockonScreenPos = _camera.WorldToScreenPoint(lockOnWorldPos);
                isLockOnVisible = lockonScreenPos.z > 0f;
                if (isLockOnVisible)
                {
                    lockonScreenPos.z = 0f;
                }
            }

            UpdateLockOnUI(hasLockOn, lockOnWorldPos, lockonScreenPos, isLockOnVisible);

            UpdateWeaponSlot(_rightWeaponReticleSlot, lockOnWorldPos, isLockOnVisible);
            UpdateWeaponSlot(_leftWeaponReticleSlot, lockOnWorldPos, isLockOnVisible);
        }

        private void UpdateLockOnUI(bool hasLockOn, Vector3 lockOnWorldPos, Vector3 lockOnScreenPos, bool isLockOnVisible)
        {
            if (!hasLockOn || !isLockOnVisible)
            {
                ResetLockOnReticle();
                return;
            }

            _lockOnReticle.position = Vector3.SmoothDamp(
                _lockOnReticle.position,
                lockOnScreenPos,
                ref _dampVelocity,
                _reticleSmoothDamp
            );

            //ここからHealthBar関連
            Vector3 healthBarTargetPosition = _camera.WorldToScreenPoint(
                lockOnWorldPos +
                _autoLockSensorStatus.TargetHealthBarOffset
            );

            //ReticleSmmothDampで移動させることでLockOnReticleと同じ速度で動くようにする
            _targetHealthBarRect.position = Vector3.SmoothDamp(
                _targetHealthBarRect.position,
                healthBarTargetPosition,
                ref _targetHealthBarDampVelocity,
                _reticleSmoothDamp
            );

            _targetHealthBar.fillAmount = _autoLockSensorStatus.TargetNormalizedHealth;
        }

        private void ResetLockOnReticle()
        {
            _lockOnReticle.position = OffScreenPosition;
            _dampVelocity = Vector3.zero;
            _targetHealthBarRect.position = OffScreenPosition;
            _targetHealthBarDampVelocity = Vector3.zero;
        }

        private void UpdateWeaponSlot(
            WeaponReticleSlot reticleSlot,
            Vector3 targetWorldPos,
            bool isLockOnVisible
        )
        {
            if(isLockOnVisible && IsInRangeWeapon(reticleSlot,targetWorldPos))
            {
                reticleSlot.Rect.position = _lockOnReticle.position;
                reticleSlot.Reticle.color = _weaponInRangeReticleColor;
                reticleSlot.DampVelocity = Vector3.zero;
                return;
            }

            UpdateWeaponReticle(reticleSlot);
        }

        private void UpdateWeaponReticle(WeaponReticleSlot reticleSlot)
        {
            reticleSlot.Reticle.color = _defaultWeaponReticleColor;

            IWeaponPartHandler handler = reticleSlot.OwnerHandler;
            RectTransform rect = reticleSlot.Rect;

            if (handler.AttackRange <= 0f)
            {
                HideWeaponReticle(reticleSlot);
                return;
            }

            Vector3 aimWorldPos = handler.AttackPointPosition + (handler.AttackPointForward * handler.AttackRange);
            Vector3 targetPos =  _camera.WorldToScreenPoint(aimWorldPos);

            if (targetPos.z <= 0f)
            {
                HideWeaponReticle(reticleSlot);
                return;
            }

            targetPos.z = 0f;

            //画面外から復帰した際のみスナップする処理
            //xのみ比較している理由はx,y,zが全て同じ値のため一軸の比較のみで成り立つため
            //+1fをしている理由はRectTransformだと座標が-9998.8888fとなることがあるためその浮動小数点の丸め誤差を吸収するため
            if (rect.position.x <= OffScreenPosition.x + 1f)
            {
                rect.position = targetPos;
                reticleSlot.DampVelocity = Vector3.zero;
                return;
            }

            rect.position = Vector3.SmoothDamp(rect.position, targetPos, ref reticleSlot.DampVelocity, _reticleSmoothDamp);
        }

        private bool IsInRangeWeapon(WeaponReticleSlot reticleSlot,Vector3 lockOnWorldPos)
        {
            IWeaponPartHandler handler = reticleSlot.OwnerHandler;
            float attackRange = handler.AttackRange;

            if (attackRange <= 0f) return false;

            Vector3 toTarget = lockOnWorldPos - handler.AttackPointPosition;
            float toTargetSqr = toTarget.sqrMagnitude;

            if (toTargetSqr > attackRange * attackRange) return false;

            float dot = Vector3.Dot(handler.AttackPointForward,toTarget);

            //銃口の正面ベクトルとターゲットの内積(cosθ >= threshold)を平方根を使わずに判定する
            return 
                dot >= 0f && 
                dot * dot >=
                _weaponInRangeDirectionThreshold *
                _weaponInRangeDirectionThreshold * toTargetSqr;

        }

        private void HideWeaponReticle(WeaponReticleSlot reticleSlot)
        {
            reticleSlot.DampVelocity = Vector3.zero;
            reticleSlot.Rect.position = OffScreenPosition;
        }

        public void Initialize(
            IAutoLockSensorStatus autoLockSensorStatus,
            IWeaponPartHandler rightHandler,
            IWeaponPartHandler leftHandler
        )
        {
            if (_isInitialized) return;

            _autoLockSensorStatus = autoLockSensorStatus;
            _rightWeaponReticleSlot = new(_rightWeaponReticle,rightHandler);
            _leftWeaponReticleSlot = new(_leftWeaponReticle, leftHandler);

            _isInitialized = true;
        }
    }
}
