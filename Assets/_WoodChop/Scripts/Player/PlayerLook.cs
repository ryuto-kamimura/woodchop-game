using UnityEngine;

namespace WoodChop
{
    /// <summary>
    /// マウスで視点を動かす。体は Yaw、カメラは Pitch を担当する。
    /// ショップを開いている間は LookEnabled を false にする。
    /// </summary>
    public sealed class PlayerLook : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private float sensitivity = 0.12f;
        [SerializeField] private float minPitch = -80f;
        [SerializeField] private float maxPitch = 80f;

        private const float MaxLookDelta = 400f;
        private const float LookIgnoreSeconds = 0.3f;

        private float _pitch;
        private bool _lookEnabled = true;
        private float _lookIgnoreUntil;

        public bool LookEnabled
        {
            get => _lookEnabled;
            set
            {
                _lookEnabled = value;
                if (value)
                {
                    _lookIgnoreUntil = Time.unscaledTime + LookIgnoreSeconds;
                }
                ApplyCursor();
            }
        }

        private void OnEnable()
        {
            _lookEnabled = true;
            _lookIgnoreUntil = Time.unscaledTime + LookIgnoreSeconds;
            ApplyCursor();
        }

        private void OnDisable()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void Update()
        {
            if (!_lookEnabled)
            {
                return;
            }

            if (Time.unscaledTime < _lookIgnoreUntil)
            {
                return;
            }

            Vector2 look = input.Look;
            look.x = Mathf.Clamp(look.x, -MaxLookDelta, MaxLookDelta);
            look.y = Mathf.Clamp(look.y, -MaxLookDelta, MaxLookDelta);
            transform.Rotate(Vector3.up, look.x * sensitivity, Space.Self);
            _pitch = Mathf.Clamp(_pitch - look.y * sensitivity, minPitch, maxPitch);
            cameraTransform.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }

        private void ApplyCursor()
        {
            bool locked = _lookEnabled;
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
