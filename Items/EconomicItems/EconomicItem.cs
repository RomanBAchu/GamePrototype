using GamePrototype.Items.EconomicItems;

public abstract class EconomicItem : Item
{
    public override bool Stackable => true;

    protected EconomicItem(uint id, string name) : base(name)
    {
        Id = id;
    }
}
