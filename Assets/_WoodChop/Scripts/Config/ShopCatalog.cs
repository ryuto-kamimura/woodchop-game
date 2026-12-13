using UnityEngine;

namespace WoodChop
{
    /// <summary>ショップに並ぶ道具と能力の一覧。初期装備もここで指定する。</summary>
    [CreateAssetMenu(menuName = "WoodChop/Shop Catalog", fileName = "ShopCatalog")]
    public sealed class ShopCatalog : ScriptableObject
    {
        [SerializeField] private ToolDefinition startingTool;
        [SerializeField] private ToolDefinition[] tools = new ToolDefinition[0];
        [SerializeField] private AbilityDefinition[] abilities = new AbilityDefinition[0];

        public ToolDefinition StartingTool => startingTool;
        public ToolDefinition[] Tools => tools;
        public AbilityDefinition[] Abilities => abilities;

        public AbilityDefinition FindAbility(AbilityKind kind)
        {
            for (int i = 0; i < abilities.Length; i++)
            {
                AbilityDefinition ability = abilities[i];
                if (ability != null && ability.Kind == kind)
                {
                    return ability;
                }
            }

            return null;
        }
    }
}
