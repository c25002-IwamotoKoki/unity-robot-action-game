using RobotAction.Core;
using RobotAction.Core.Sensor;
using UnityEngine;
using UnityEngine.UI;

namespace RobotAction.UI.Sensor
{
    public sealed class ReticleHudView : MonoBehaviour
    {
        private readonly Vector3 OffScreenPosition = new Vector3(-9999f, -9999f, -9999f);

        [SerializeField] private RectTransform _lockOnReticle;
        [SerializeField] private Image _targetHealthBar;
        [SerializeField] private Image _rightWeaponReticle;
        [SerializeField] private Image _leftWeaponReticle;
        [SerializeField] private Camera _camera;
        [SerializeField] private float _reticleSmoothDamp;

        // ImageのfillAmount操作と毎フレームの座標更新を両立し、ネイティブ層へのアクセス負荷軽減のためのキャッシュ
        private RectTransform _targetHealthBarRect;
        private RectTransform _rightWeaponReticleRect;
        private RectTransform _leftWeaponReticleRect;
        private IAutoLockSensorStatus _autoLockSensorStatus;
        private IWeaponPartHandler _rightWeaponPartHandler;
        private IWeaponPartHandler _leftWeaponPartHandler;
        private Vector3 _dampVelocity;
        private Vector3 _targetHealthBarDampVelocity;
        private Vector3 _rightWeaponReticleDampVelocity;
        private Vector3 _leftWeaponReticleDampVelocity;
        private bool _isInitialized;

        private void Awake()
        {
            _targetHealthBarRect = _targetHealthBar.rectTransform;
            _rightWeaponReticleRect = _rightWeaponReticle.rectTransform;
            _leftWeaponReticleRect = _leftWeaponReticle.rectTransform;
        }

        private void LateUpdate()
        {
            UpdateLockOnUI();

            UpdateWeaponReticle(_rightWeaponReticleRect, _rightWeaponPartHandler, ref _rightWeaponReticleDampVelocity);
            UpdateWeaponReticle(_leftWeaponReticleRect, _leftWeaponPartHandler, ref _leftWeaponReticleDampVelocity);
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

        private void UpdateWeaponReticle(RectTransform rect,IWeaponPartHandler handler, ref Vector3 dampVelocity)
        {
            if(handler.AttackRange == 0f)
            {
                rect.position = OffScreenPosition;
                dampVelocity = Vector3.zero;
                return;
            }

            Vector3 aimWorldPos = handler.AttackPointPosition + (handler.AttackPointForward * handler.AttackRange);
            Vector3 targetPos =  _camera.WorldToScreenPoint(aimWorldPos);

            if (targetPos.z <= 0f)
            {
                rect.position = OffScreenPosition;
                dampVelocity = Vector3.zero;
                return;
            }

            targetPos.z = 0f;

            //画面外から復帰した際のみスナップする処理
            //xのみ比較している理由はx,y,zが全て同じ値のため一軸の比較のみで成り立つため
            //+1fをしている理由はRectTransformだと座標が9998.8888fとなることがあるためその浮動小数点の丸め誤差を吸収するため
            if (rect.position.x <= OffScreenPosition.x + 1f)
            {
                rect.position = targetPos;
                dampVelocity = Vector3.zero;
                return;
            }

            rect.position = Vector3.SmoothDamp(rect.position,targetPos,ref dampVelocity,_reticleSmoothDamp);
        }

        public void Initialize(
            IAutoLockSensorStatus autoLockSensorStatus,
            IWeaponPartHandler rightHandler,
            IWeaponPartHandler leftHandler
        )
        {
            if (_isInitialized) return;

            _autoLockSensorStatus = autoLockSensorStatus;
            _rightWeaponPartHandler = rightHandler;
            _leftWeaponPartHandler = leftHandler;

            _isInitialized = true;
        }
    }
}
