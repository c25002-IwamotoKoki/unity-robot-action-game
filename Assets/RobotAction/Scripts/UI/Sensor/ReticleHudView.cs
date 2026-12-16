using RobotAction.Core.Sensor;
using UnityEngine;
using UnityEngine.UI;

namespace RobotAction.UI.Sensor
{
    public sealed class ReticleHudView : MonoBehaviour
    {
        private readonly Vector3 OffScreenPosition = new Vector3(-9999f,-9999f,-9999f);

        [SerializeField] private RectTransform _lockOnReticle;
        [SerializeField] private Image _targetHealthBar;
        [SerializeField] private Camera _camera;
        [SerializeField] private float _reticleSmoothDamp;

        // ImageのfillAmount操作と毎フレームの座標更新を両立し、ネイティブ層へのアクセス負荷軽減のためのキャッシュ
        private RectTransform _targetHealthBarRect;
        private IAutoLockSensorStatus _autoLockSensorStatus;
        private Vector3 _dampVelocity;
        private Vector3 _targetHealthBarDampVelocity;

        private void Awake()
        {
            _targetHealthBarRect = _targetHealthBar.rectTransform;
        }

        private void LateUpdate()
        {
            if (_autoLockSensorStatus.IsActive && _autoLockSensorStatus.HasLockOnTarget)
            {
                Vector3 targetPosition = _camera.WorldToScreenPoint(_autoLockSensorStatus.CurrentLockOnPosition);

                if (targetPosition.z < 0) return;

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
            else
            {
                _lockOnReticle.position = OffScreenPosition;
                _dampVelocity = Vector3.zero;
                _targetHealthBarRect.position = OffScreenPosition;
                _targetHealthBarDampVelocity = Vector3.zero;
            }
        }

        public void Initialized(IAutoLockSensorStatus autoLockSensorStatus)
        {
            _autoLockSensorStatus = autoLockSensorStatus;
        }
    }
}
