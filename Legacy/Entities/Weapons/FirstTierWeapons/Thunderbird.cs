namespace Legacy.Entities.Weapons
{
    internal class Thunderbird : Weapon,IPassiveSpecial
    {
        private Location _location;
        public Thunderbird()
        {
            Name = "Буревестник";
            OriginDmg = Damage = 2m;
            Description = "Быть может, гром не так уж страшен. Однако, молния что следует за ним, сразит не только небеса.";
            Special = $"Увеличивает свой показатель урона вдвое, при посещении новой локации.";
            InventoryColor = ConsoleColor.DarkCyan;

            _location = Core.Game.Location;
        }
        public void PassiveCast(Hero hero)
        {
            if(_location != Core.Game.Location)
            {
                _location = Core.Game.Location;
                OriginDmg = Damage = OriginDmg * 2;
            }
        }
    }
}
