using GamePrototype.Items.EconomicItems;
using GamePrototype.Utils;

namespace GamePrototype.Items.EquipItems
{
    public abstract class EquipItem : Item
    {
        private uint _durability;
        private uint _maxDurability;

        public uint Durability => _durability;
        public uint MaxDurability => _maxDurability;
        public override bool Stackable => false;

        public abstract EquipSlot Slot { get; }

        protected EquipItem(uint maxDurability, string name) : base(name)
        {
            if (maxDurability == 0)
                throw new ArgumentException("MaxDurability not 0.", nameof(maxDurability));

            _maxDurability = maxDurability;
            _durability = maxDurability;  // Инициализация
        }

        
        // Уменьшает прочность. Если delta > Durability, прочность становится 0.        
        public void ReduceDurability(uint delta)
        {
            _durability = delta > _durability ? 0 : _durability - delta;
        }

        
        // Восстанавливает прочность. Не превышает MaxDurability.        
        public void Repair(uint delta)
        {
            var newDurability = _durability + delta;
            _durability = newDurability > _maxDurability ? _maxDurability : newDurability;
        }

        
        // Полностью восстанавливает прочность.        
        public void FullRepair()
        {
            _durability = _maxDurability;
        }
    }
}
