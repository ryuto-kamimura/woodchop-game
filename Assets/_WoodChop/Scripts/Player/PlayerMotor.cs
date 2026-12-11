using UnityEngine;

namespace WoodChop
{
    /// <summary>
    /// CharacterController で一人称の移動を行う。
    /// 移動速度は能力強化から変更できるよう MoveSpeed を公開する。
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerMotor : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private float moveSpeed = 4f;
        [SerializeField] private float gravity = -20f;
        [SerializeField] private float respawnY = -2f;
        [SerializeField] private Vector3 respawnPosition = new Vector3(0f, 0.3f, -10.5f);

        private CharacterController _controller;
        private float _verticalVelocity;

        public float MoveSpeed
        {
            get => moveSpeed;
            set => moveSpeed = Mathf.Max(0f, value);
        }

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
        }

        private void Update()
        {
            Vector2 move = input.Move;
            Vector3 direction = transform.right * move.x + transform.forward * move.y;
            if (direction.sqrMagnitude > 1f)
            {
                direction.Normalize();
            }

            if (_controller.isGrounded && _verticalVelocity < 0f)
            {
                _verticalVelocity = -2f;
            }
            else
            {
                _verticalVelocity += gravity * Time.deltaTime;
            }

            Vector3 velocity = direction * moveSpeed + Vector3.up * _verticalVelocity;
            _controller.Move(velocity * Time.deltaTime);

            if (transform.position.y < respawnY)
            {
                Respawn();
            }
        }

        private void Respawn()
        {
            _verticalVelocity = 0f;
            _controller.enabled = false;
            transform.position = respawnPosition;
            _controller.enabled = true;
        }
    }
}
