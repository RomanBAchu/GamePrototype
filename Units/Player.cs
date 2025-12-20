using GamePrototype.Items.EconomicItems;
using GamePrototype.Items.EquipItems;
using GamePrototype.Utils;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace GamePrototype.Units
{
    public sealed class Player : Unit
    {
        private readonly Dictionary<EquipSlot, EquipItem> _equipment = new();

        public Inventory Inventory { get; private set; }


        public Player(string name, uint health, uint maxHealth, uint baseDamage) : base(name, health, maxHealth, baseDamage)
        {

            Inventory = new Inventory(10);

        }

        public override uint GetUnitDamage()
        {
            if (_equipment.TryGetValue(EquipSlot.Weapon, out var item) && item is Weapon weapon)
            {
                return BaseDamage + weapon.Damage;
            }
            return BaseDamage;
        }

        

        public override void AddItemToInventory(Item item)
        {
            if (item is EquipItem equipItem)
            {
                if (_equipment.TryGetValue(equipItem.Slot, out var existingItem))
                {
                    // Если слот занят — спрашиваем игрока
                    Console.WriteLine($"Slot {equipItem.Slot} full {existingItem.Name}.");
                    Console.WriteLine($"Changet on {equipItem.Name}? (yes/no)");

                    var input = Console.ReadLine()?.ToLower();
                    if (input == "yes")
                    {
                        _equipment[equipItem.Slot] = equipItem;
                        Console.WriteLine($"Equip {equipItem.Name} get.");
                        return;
                    }
                    else
                    {
                        Console.WriteLine("Not changed.");
                        return;
                    }
                }
                else
                {
                    // Если слот свободен — надеваем
                    _equipment.TryAdd(equipItem.Slot, equipItem);
                    Console.WriteLine($"Equip {equipItem.Name} get.");
                    return;
                }
            }

            // Если это не экипировка — добавляем в инвентарь
            base.AddItemToInventory(item);
        }


        private void UseEconomicItem(EconomicItem economicItem)
        {
            if (economicItem is HealthPotion healthPotion)
            {
                Health += healthPotion.HealthRestore;
                Console.WriteLine($"Resume {healthPotion.HealthRestore} HP.");
            }

        }


        protected override uint CalculateAppliedDamage(uint damage)
        {
            if (_equipment.TryGetValue(EquipSlot.Armour, out var item) && item is Armour armour)
            {
                armour.ReduceDurability(1);
                Console.WriteLine($"Your {armour.Name} - 1 Durability. Result: {armour.Durability}");
                damage = (uint)(damage * (1 - armour.Defence / 100f)); 
            }
            return damage;
        }

        public override void HandleCombatComplete()
        {
            if (Inventory?.Items == null) return;

            var items = Inventory.Items;
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i] is EconomicItem economicItem)
                {
                    UseEconomicItem(economicItem);                    
                }
            }
        }       



        public override string ToString()
        {
            var builder = new StringBuilder();
            builder.AppendLine(Name);
            builder.AppendLine($"Health {Health}/{MaxHealth}");
            builder.AppendLine("Loot:");
            var items = Inventory.Items;
            for (int i = 0; i < items.Count; i++)
            {
                builder.AppendLine($"[{items[i].Name}] : {items[i].Amount}");
            }
            return builder.ToString();
        }

        public void UseGrindstone()
        {
            var grindstone = Inventory.Items.OfType<Grindstone>().FirstOrDefault();
            if (grindstone == null) {  return; }

            if (_equipment.TryGetValue(EquipSlot.Weapon, out var item) && item is Weapon weapon)
            {
                grindstone.UseOnWeapon(weapon, Inventory);
                Console.WriteLine("Grindstone used and removed from inventory.");
            
            }
        }

        public bool EquipItem(EquipItem item)
        {
            var slot = item.Slot;

            if (item == null)
            {
                Console.WriteLine("Cannot equip null item!");
                return false;
            }

            // Если слот занят — запрашиваем подтверждение
            if (_equipment.ContainsKey(slot))
            {
                Console.Write($"Changet {_equipment[slot].Name} on {item.Name}? (Yes/No): ");
                var response = Console.ReadLine();

                if (response?.ToLower() != "yes")
                {
                    Console.WriteLine("Change no.");
                    return false;
                }
            }

            _equipment[slot] = item;
            Console.WriteLine($"{item.Name} equip in {slot}.");
            return true;
        }




    }
}
