using GamePrototype.Dungeon;
using GamePrototype.Utils;

namespace GamePrototype.Items.EquipItems
{
    public sealed class IronHelmet : Armour
    {
        public IronHelmet(uint id, string name, int defence, uint durability)
            : base(id, name, defence, durability) { }

        public override EquipSlot Slot => EquipSlot.Helmet;
                
    }
}
