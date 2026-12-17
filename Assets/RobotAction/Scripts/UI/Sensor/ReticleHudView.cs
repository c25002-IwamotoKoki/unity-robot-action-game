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

            public WeaponReticleSlot(Image reticle,IWeaponPartHandler ownerHandler)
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
        [SerializeField] private float _reticleSmoothDamp;

        // ImageのfillAmount操作と毎フレームの座標更新を両立し、ネイティブ層へのアクセス負荷軽減のためのキャッシュ
        private RectTransform _targetHealthBarRect;
        private WeaponReticleSlot _rightWeaponReticleSlot;
        private WeaponReticleSlot _leftWeaponReticleSlot;
        private IAutoLockSensorStatus _autoLockSensorStatus;
        private Vector3 _dampVelocity;
        private Vector3 _targetHealthBarDampVelocity;
        private bool _isInitialized;

        private void Awake()
        {
            _targetHealthBarRect = _targetHealthBar.rectTransform;
        }

        private void LateUpdate()
        {
            if (!_isInitialized) return;

            UpdateLockOnUI();

            UpdateWeaponReticle(_rightWeaponReticleSlot);
            UpdateWeaponReticle(_leftWeaponReticleSlot);
        }

        private void UpdateLockOnUI()
        {

            if (!_autoLockSensorStatus.IsActive || !_autoLockSensorStatus.HasLockOnTarget)
            {
                ResetLockOnReticle();
                return;
            }

            Vector3 targetPosition = _camera.WorldToScreenPoint(_autoLockSensorStatus.CurrentLockOnPosition);

            if (targetPosition.z < 0) return;

            targetPosition.z = 0f;

            _lockOnReticle.position = Vector3.SmoothDamp(
                _lockOnReticle.position,
                targetPosition,
                ref _dampVelocity,
                _reticleSmoothDamp
            );

            //ここからHealthBar関連
            Vector3 healthBarTargetPosition = _camera.WorldToScreenPoint(
                _autoLockSensorStatus.CurrentLockOnPosition +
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

        private void UpdateWeaponReticle(WeaponReticleSlot reticleSlot)
        {
            IWeaponPartHandler handler = reticleSlot.OwnerHandler;
            RectTransform rect = reticleSlot.Rect;

            if(handler.AttackRange == 0f)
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

            rect.position = Vector3.SmoothDamp(rect.position,targetPos,ref reticleSlot.DampVelocity,_reticleSmoothDamp);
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
