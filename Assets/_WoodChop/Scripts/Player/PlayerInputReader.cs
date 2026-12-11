using UnityEngine;
using UnityEngine.InputSystem;

namespace WoodChop
{
    /// <summary>
    /// InputSystem_Actions の Player マップを読み、他のコンポーネントへ渡す。
    /// アクションの追加は Assets/InputSystem_Actions.inputactions で行う。
    /// </summary>
    public sealed class PlayerInputReader : MonoBehaviour
    {
        private const string PlayerMapName = "Player";

        [SerializeField] private InputActionAsset actions;

        private InputActionMap _playerMap;
        private InputAction _move;
        private InputAction _look;
        private InputAction _chop;
        private InputAction _interact;
        private InputAction _toggleShop;
        private InputAction _close;

        public Vector2 Move => _move.ReadValue<Vector2>();
        public Vector2 Look => _look.ReadValue<Vector2>();
        public bool ChopPressed => _chop.WasPressedThisFrame();
        public bool ChopHeld => _chop.IsPressed();
        public bool InteractPressed => _interact.WasPressedThisFrame();
        public bool ToggleShopPressed => _toggleShop.WasPressedThisFrame();
        public bool ClosePressed => _close.WasPressedThisFrame();

        private void Awake()
        {
            if (actions == null)
            {
                Debug.LogError("PlayerInputReader: InputActionAsset が設定されていません。", this);
                enabled = false;
                return;
            }

            _playerMap = actions.FindActionMap(PlayerMapName, true);
            _move = _playerMap.FindAction("Move", true);
            _look = _playerMap.FindAction("Look", true);
            _chop = _playerMap.FindAction("Attack", true);
            _interact = _playerMap.FindAction("Interact", true);
            _toggleShop = _playerMap.FindAction("ToggleShop", true);
            _close = _playerMap.FindAction("Close", true);
        }

        private void OnEnable()
        {
            if (actions != null)
            {
                actions.Enable();
            }
        }

        private void OnDisable()
        {
            if (actions != null)
            {
                actions.Disable();
            }
        }
    }
}
