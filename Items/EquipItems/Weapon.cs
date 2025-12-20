using GamePrototype.Items.EquipItems;
using GamePrototype.Utils;

public class Weapon : EquipItem // Пришлось убрать что б дать доступ для новых оружий
{
    public uint Damage { get; }


    // Конструктор с id, name, damage, durability
    public Weapon(uint id, string name, uint damage, uint durability)
        : base(durability, name)  
    {
        Damage = damage;
        Id = id;
    }

    public override EquipSlot Slot => EquipSlot.Weapon;
}