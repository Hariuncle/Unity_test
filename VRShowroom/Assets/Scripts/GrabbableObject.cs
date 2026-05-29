using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace VRShowroom
{
    /// <summary>
    /// 전시품을 컨트롤러로 잡고, 놓을 때 던질 수 있게 한다.
    /// XR Interaction Toolkit 3.x 의 XRGrabInteractable 을 자동 부착·설정하므로
    /// 에디터에서 별도 컴포넌트를 달지 않아도 동작한다.
    /// 잡는 순간 살짝 커지고 색이 밝아지는 시각 피드백과 햅틱을 제공한다.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(Collider))]
    public class GrabbableObject : MonoBehaviour
    {
        [Header("피드백")]
        [Tooltip("잡았을 때 적용할 크기 배율")]
        public float grabScaleMultiplier = 1.15f;
        [Tooltip("잡았을 때 햅틱 진동 세기 (0~1)")]
        [Range(0f, 1f)] public float hapticAmplitude = 0.4f;
        [Tooltip("잡았을 때 햅틱 진동 지속 시간 (초)")]
        public float hapticDuration = 0.1f;

        private XRGrabInteractable _interactable;
        private Vector3 _originalScale;
        private Renderer _renderer;
        private Color _originalEmission;
        private bool _hasEmission;

        private void Awake()
        {
            _originalScale = transform.localScale;
            _renderer = GetComponent<Renderer>();

            _interactable = GetComponent<XRGrabInteractable>();
            if (_interactable == null)
                _interactable = gameObject.AddComponent<XRGrabInteractable>();

            _interactable.movementType = XRBaseInteractable.MovementType.VelocityTracking;
            _interactable.throwOnDetach = true;
            _interactable.useDynamicAttach = true;

            CacheEmission();
        }

        private void OnEnable()
        {
            _interactable.selectEntered.AddListener(OnGrabbed);
            _interactable.selectExited.AddListener(OnReleased);
        }

        private void OnDisable()
        {
            _interactable.selectEntered.RemoveListener(OnGrabbed);
            _interactable.selectExited.RemoveListener(OnReleased);
        }

        private void OnGrabbed(SelectEnterEventArgs args)
        {
            transform.localScale = _originalScale * grabScaleMultiplier;
            SetHighlight(true);
            SendHaptics(args.interactorObject);
        }

        private void OnReleased(SelectExitEventArgs args)
        {
            transform.localScale = _originalScale;
            SetHighlight(false);
        }

        private void CacheEmission()
        {
            if (_renderer == null) return;
            var mat = _renderer.material;
            _hasEmission = mat.HasProperty("_EmissionColor");
            if (_hasEmission)
            {
                _originalEmission = mat.GetColor("_EmissionColor");
                mat.EnableKeyword("_EMISSION");
            }
        }

        private void SetHighlight(bool on)
        {
            if (!_hasEmission || _renderer == null) return;
            var mat = _renderer.material;
            Color target = on ? mat.color * 0.5f : _originalEmission;
            mat.SetColor("_EmissionColor", target);
        }

        private void SendHaptics(IXRInteractor interactor)
        {
            if (interactor is XRBaseInputInteractor controllerInteractor)
            {
                controllerInteractor.SendHapticImpulse(hapticAmplitude, hapticDuration);
            }
        }
    }
}
