using Legacy.Entities.Enemies;
using Legacy.Entities.Items;
using Legacy.Entities.Weapons;

namespace Legacy
{
    public class Inventory
    {
        public List<Weapon> Weapons = new List<Weapon>();
        public List<Item> Items = new List<Item>();
    }
}
