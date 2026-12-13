using System.Collections.Generic;

namespace WoodChop
{
    /// <summary>持っている道具と、いま装備している道具。</summary>
    public sealed class ToolLoadout
    {
        private readonly HashSet<ToolDefinition> _owned = new HashSet<ToolDefinition>();

        public ToolDefinition Equipped { get; private set; }

        public void Add(ToolDefinition tool, bool equip)
        {
            if (tool == null)
            {
                return;
            }

            _owned.Add(tool);
            if (equip)
            {
                Equipped = tool;
            }
        }

        public bool IsOwned(ToolDefinition tool)
        {
            return tool != null && _owned.Contains(tool);
        }

        public bool TryEquip(ToolDefinition tool)
        {
            if (!IsOwned(tool))
            {
                return false;
            }

            Equipped = tool;
            return true;
        }
    }
}
