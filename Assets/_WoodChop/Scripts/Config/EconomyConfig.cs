using UnityEngine;

namespace WoodChop
{
    [CreateAssetMenu(menuName = "WoodChop/Economy Config", fileName = "EconomyConfig")]
    public sealed class EconomyConfig : ScriptableObject
    {
        [SerializeField] private int logPrice = 2;
        [SerializeField] private int initialCapacity = 20;

        public int LogPrice => logPrice;
        public int InitialCapacity => initialCapacity;
    }
}
