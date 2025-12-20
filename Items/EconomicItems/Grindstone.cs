using GamePrototype.Items.EquipItems;
using GamePrototype.Units;
using GamePrototype.Utils;
using System.Linq;

namespace GamePrototype.Items.EconomicItems
{
    public sealed class Grindstone : EconomicItem
    {
        public override bool Stackable => false;

        // Если EconomicItem требует id, добавьте его
        public Grindstone(uint id, string name) : base(id, name) { }

        // Метод для использования камня (вызывается извне)
        public bool UseOnWeapon(Weapon weapon, Inventory inventory)
        {
            if (weapon == null)
            {
                Console.WriteLine("Not Weapon for Fix!");
                return false;
            }

            if (inventory == null)
            {
                Console.WriteLine("Inventory not initial!");
                return false;
            }

            // Ремонт оружия
            weapon.FullRepair();  // Или Repair(delta) — зависит от логики
            Console.WriteLine($"Weapon {weapon.Name} its fulll Fixed!");

            // Удаляем точильный камень из инвентаря
            inventory.TryRemove(this);
            return true;
        }
    }
}
