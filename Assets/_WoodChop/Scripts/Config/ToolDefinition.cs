using UnityEngine;

namespace WoodChop
{
    [CreateAssetMenu(menuName = "WoodChop/Tool", fileName = "Tool")]
    public sealed class ToolDefinition : ScriptableObject
    {
        [SerializeField] private string displayName = "Axe";
        [SerializeField] private int damage = 1;
        [SerializeField] private float interval = 0.8f;
        [SerializeField] private float range = 2.5f;
        [SerializeField] private int price;

        public string DisplayName => displayName;
        public int Damage => damage;
        public float Interval => interval;
        public float Range => range;
        public int Price => price;
    }
}
