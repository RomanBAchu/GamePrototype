using GamePrototype.Items.EconomicItems;
using GamePrototype.Items.EquipItems;
using GamePrototype.Units;

namespace GamePrototype.Utils
{
    public class UnitFactoryDemo
    {
        public static Unit CreatePlayer(string name)
        {
            var player = new Player(name, 30, 30, 6);

            // Поменял порядок параметров: id, name, damage, durability
            player.AddItemToInventory(new Weapon(1, "Sword", 15, 50));

            // И тут поменял очередь
            player.AddItemToInventory(new Armour(2, "Armour", 10, 40));

            player.AddItemToInventory(new HealthPotion(2, "Potion"));

            return player;
        }

        public static Unit CreateGoblinEnemy() => new Goblin(GameConstants.Goblin, 18, 18, 2);
    }
}
