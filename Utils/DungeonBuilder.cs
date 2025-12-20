using GamePrototype.Dungeon;
using GamePrototype.Items.EconomicItems;
using GamePrototype.Items.EquipItems; // Добавьте, если IronHelmet в другом namespace

namespace GamePrototype.Utils
{
    public static class DungeonBuilder
    {
        public static DungeonRoom BuildDungeon()
        {
            var enter = new DungeonRoom("Enter");
            var monsterRoom = new DungeonRoom("Monster", UnitFactoryDemo.CreateGoblinEnemy());
            var emptyRoom = new DungeonRoom("Empty");
            var lootRoom = new DungeonRoom("Loot1", new Gold(1));
            var lootStoneRoom = new DungeonRoom("Loot1", new Grindstone(3, "Stone"));
            var finalRoom = new DungeonRoom("Final", new Grindstone(4, "Stone1"));

            // Комната со шлемом
            var helmetLoot = new DungeonRoom("Loot", new IronHelmet(1, "Железный шлем", 15, 60));

            // Связываем комнаты
            enter.TrySetDirection(Direction.Right, monsterRoom);
            enter.TrySetDirection(Direction.Left, emptyRoom);

            monsterRoom.TrySetDirection(Direction.Forward, lootRoom);
            monsterRoom.TrySetDirection(Direction.Left, emptyRoom);

            emptyRoom.TrySetDirection(Direction.Forward, lootStoneRoom);
            emptyRoom.TrySetDirection(Direction.Right, helmetLoot); // Новый переход


            lootRoom.TrySetDirection(Direction.Forward, finalRoom);
            lootStoneRoom.TrySetDirection(Direction.Forward, finalRoom);
            helmetLoot.TrySetDirection(Direction.Forward, finalRoom); // Связь с финалом


            return enter;
        }
    }
}
