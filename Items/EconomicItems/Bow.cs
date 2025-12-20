using GamePrototype.Utils;

namespace GamePrototype.Items.EquipItems
{
    public sealed class Bow : Weapon
    {
        public Bow(uint id, string name, uint damage, uint durability)
            : base(id, name, damage, durability) { }

        public override EquipSlot Slot => EquipSlot.RangeWeapon;
    }
}
