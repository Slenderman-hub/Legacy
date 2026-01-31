namespace Legacy.Entities.Weapons
{
    public class Weapon : Entity
    {

        public Weapon() 
        {
            Icon = '!';
            IconColor = ConsoleColor.Magenta;
        }
        public string Name { get; protected set; } = string.Empty;
        public string Description { get; protected set; } = string.Empty;
        public string Special { get; protected set; } = string.Empty;
        public decimal Damage { get; set; } = 0;
        public decimal OriginDmg { get; set; } = 0;
        public ConsoleColor InventoryColor { get; protected set; } = ConsoleColor.White;
        public void HeroPickUp()
        {
            base.Death();
            Core.Game.Hero.Inventory.Weapons.Add(this);
            Core.Game.Logger.Log($"Вы находите оружие [{Name}].",ConsoleColor.Magenta);
            SoundPlayer.Play("Weapon.mp3");
        }
    }
}