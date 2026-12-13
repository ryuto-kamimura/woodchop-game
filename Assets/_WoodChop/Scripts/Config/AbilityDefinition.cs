using UnityEngine;

namespace WoodChop
{
    /// <summary>能力 1 種類の設定。コストは 初期コスト × 成長率^レベル。</summary>
    [CreateAssetMenu(menuName = "WoodChop/Ability", fileName = "Ability")]
    public sealed class AbilityDefinition : ScriptableObject
    {
        [SerializeField] private AbilityKind kind;
        [SerializeField] private string displayName = "Ability";
        [SerializeField] private string description = "";
        [SerializeField] private int basePrice = 50;
        [SerializeField] private float priceGrowth = 1.6f;
        [SerializeField] private float perLevelValue = 1f;

        public AbilityKind Kind => kind;
        public string DisplayName => displayName;
        public string Description => description;
        public int BasePrice => basePrice;
        public float PriceGrowth => priceGrowth;
        public float PerLevelValue => perLevelValue;
    }
}
