using GamePrototype.Items.EquipItems;
using GamePrototype.Utils;

public class Armour : EquipItem // Убрал силед
{
    public int Defence { get; }


    // Конструктор с id, name, defence, durability
    public Armour(uint id, string name, int defence, uint durability)
        : base(durability, name)
    {
        Defence = defence;
        Id = id;
    }

    public override EquipSlot Slot => EquipSlot.Armour;
}
