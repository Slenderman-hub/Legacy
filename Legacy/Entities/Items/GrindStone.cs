using Legacy.Entities.Weapons;
using Legacy.Entities.Enemies;

namespace Legacy.Entities.Items
{
    public class GrindStone : Item
    {
        private const decimal _bonusDmg = 0.25m;
        public GrindStone()
        {
            Name = "Точильный камень";
            Description = "В наши дни, такие камни на дороге не валяются!";
            Special = $"Увеличивает урон экипированного оружия на [{_bonusDmg}].";
            InventoryColor = ConsoleColor.DarkYellow;
        }
        public override void UseOnEnemy(Enemy enemy)
        {
            base.UseOnEnemy(enemy);
            enemy.LootWeapons.Add(new MonsterWeapon(enemy.Damage));
            enemy.Damage *= 2;
            enemy.Stagger -= 5;
            enemy.IconColor = ConsoleColor.DarkRed;
            Core.Game.Logger.Log($"[{enemy.Name}] жаждет яростной битвы", ConsoleColor.DarkRed);
        }

        public override void UseOnHero(Hero hero) 
        {
            base.UseOnHero(hero);
            hero.EquippedWeapon.OriginDmg += 0.5m;
            hero.EquippedWeapon.Damage = hero.EquippedWeapon.OriginDmg;
            Core.Game.Logger.Log($"[{hero.EquippedWeapon.Name}] наточен до блеска", ConsoleColor.DarkGreen);
        } 
            

    }

}
