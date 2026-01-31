using Legacy.Entities.Enemies;

namespace Legacy.Entities.Items
{
    public class Item : Entity
    {
        public string Name { get; protected set; } = string.Empty;
        public string Description { get; protected set; } = string.Empty;
        public string Special { get; protected set; } = string.Empty;
        public ConsoleColor InventoryColor { get; protected set; } = ConsoleColor.White;
        public Item()
        {
            Icon = '?';
            IconColor = ConsoleColor.Green;
        }

        
        public virtual void Consume()
        {
            Core.Game.Hero.EquippedItem = null;
            Core.Game.Hero.Inventory.Items.Remove(this);
            SoundPlayer.Play("UseItem.mp3");
        }

        public virtual void UseOnEnemy(Enemy enemy)
        {
            Consume();
        }

        public virtual void UseOnHero(Hero hero)
        {
            Consume();
        }

        public void HeroPickUp()
        {
            base.Death();
            Core.Game.Hero.Inventory.Items.Add(this);
            Core.Game.Logger.Log($"Вы находите предмет [{Name}].", ConsoleColor.DarkGreen);
            SoundPlayer.Play("UseItem.mp3");
        }
    }
}
