using UnityEngine;

namespace WoodChop
{
    /// <summary>
    /// ショップで買った道具と能力を、プレイヤーの各コンポーネントへ反映する。
    /// 計算は ShopLogic / AbilityLevels に任せる。
    /// </summary>
    public sealed class PlayerProgression : MonoBehaviour
    {
        [SerializeField] private PlayerState playerState;
        [SerializeField] private ShopCatalog catalog;
        [SerializeField] private PlayerMotor motor;
        [SerializeField] private ChopController chopController;

        private ToolLoadout _loadout;
        private AbilityLevels _abilities;
        private float _baseMoveSpeed;
        private int _baseCapacity;

        public ShopCatalog Catalog => catalog;
        public ToolLoadout Loadout => _loadout;
        public AbilityLevels Abilities => _abilities;

        private void Awake()
        {
            _loadout = new ToolLoadout();
            _abilities = new AbilityLevels();

            if (catalog != null && catalog.StartingTool != null)
            {
                _loadout.Add(catalog.StartingTool, true);
            }
        }

        private void Start()
        {
            _baseMoveSpeed = motor != null ? motor.MoveSpeed : 4f;
            _baseCapacity = playerState != null && playerState.Inventory != null
                ? playerState.Inventory.Capacity
                : 20;

            ApplyTool();
            ApplyAbilities();
        }

        public bool BuyTool(ToolDefinition tool)
        {
            if (playerState == null)
            {
                return false;
            }

            if (!ShopLogic.TryBuyTool(playerState.Wallet, _loadout, tool))
            {
                return false;
            }

            ApplyTool();
            return true;
        }

        public bool BuyAbility(AbilityDefinition ability)
        {
            if (playerState == null)
            {
                return false;
            }

            if (!ShopLogic.TryLevelUp(playerState.Wallet, _abilities, ability))
            {
                return false;
            }

            ApplyAbilities();
            return true;
        }

        private void ApplyTool()
        {
            if (chopController != null && _loadout.Equipped != null)
            {
                chopController.EquipTool(_loadout.Equipped);
            }
        }

        private void ApplyAbilities()
        {
            if (_abilities == null)
            {
                return;
            }

            AbilityDefinition swing = FindAbility(AbilityKind.SwingSpeed);
            if (chopController != null)
            {
                chopController.SwingIntervalMultiplier = swing != null
                    ? _abilities.SwingMultiplier(swing.PerLevelValue)
                    : 1f;
            }

            AbilityDefinition speed = FindAbility(AbilityKind.MoveSpeed);
            if (motor != null)
            {
                float bonus = speed != null ? _abilities.MoveSpeedBonus(speed.PerLevelValue) : 0f;
                motor.MoveSpeed = _baseMoveSpeed + bonus;
            }

            AbilityDefinition capacity = FindAbility(AbilityKind.Capacity);
            if (playerState != null && playerState.Inventory != null)
            {
                int bonus = capacity != null
                    ? _abilities.CapacityBonus(Mathf.RoundToInt(capacity.PerLevelValue))
                    : 0;
                playerState.Inventory.SetCapacity(_baseCapacity + bonus);
            }

            AbilityDefinition logValue = FindAbility(AbilityKind.LogValue);
            if (playerState != null)
            {
                int bonus = logValue != null
                    ? _abilities.LogPriceBonus(Mathf.RoundToInt(logValue.PerLevelValue))
                    : 0;
                playerState.SetLogPriceBonus(bonus);
            }
        }

        private AbilityDefinition FindAbility(AbilityKind kind)
        {
            return catalog != null ? catalog.FindAbility(kind) : null;
        }
    }
}
