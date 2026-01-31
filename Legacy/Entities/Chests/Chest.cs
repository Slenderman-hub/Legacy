using Legacy.Entities.Items;
using Legacy.Entities.Enemies;
namespace Legacy.Entities
{
    public class Chest : Entity
    {
        private Item _item = null;
        private int _gold = 0;
        public Chest()
        {
            Icon = '#';
            IconColor = ConsoleColor.Yellow;
        }
        public virtual void Open(Entity entity)
        {
            base.Death();
            var result = Random.Shared.Next(1, 101);

            if (result == 100)
            {
                TrapSpawn();
                
                return;
            }
            else if(result >= 90)
                _item = new GrindStone();
            else if (result >= 70)
                _item = new HealingPotion();
            else if (result <= 50)
                _gold = result / 4;
            else
                _gold = 5;

            if (entity is DeathSeeker deathSeeker)
                DeathSeekerOpen(deathSeeker);
            else if (entity is Hero hero)
                HeroOpen(hero);
        }

        protected virtual void DeathSeekerOpen(DeathSeeker deathSeeker)
        {
            if (_item != null)
                deathSeeker.LootItems.Add(_item);
            if (_gold > 0)
                deathSeeker.Gold += _gold;
        }

        protected virtual void HeroOpen(Hero hero)
        {
            if (_item != null)
            {
                hero.Inventory.Items.Add(_item);
                Core.Game.Logger.Log($"Вы нашли [{_item.Name}].", ConsoleColor.DarkYellow);
                SoundPlayer.Play("UseItem.mp3");
            }
            if (_gold != 0)
            {
                hero.Gold += _gold;
                Core.Game.Logger.Log($"Вы нашли [{_gold}] золота.", ConsoleColor.Yellow);
                SoundPlayer.Play("Chest.mp3");
            }
        }
        




        protected virtual void TrapSpawn()
        {
            Mimic mimic = new Mimic();
            mimic.Spawn(Pos);
            FloorSession.WriteNewPosition('M', mimic.Pos, mimic.IconColor);
            SoundPlayer.Play("Mimic.mp3");
            Thread.Sleep(1000);

        }
    }
}
