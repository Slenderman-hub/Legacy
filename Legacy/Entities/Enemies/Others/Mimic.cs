using Legacy.Entities.Weapons;
namespace Legacy.Entities.Enemies
{
    public class Mimic : Enemy
    {
        public Mimic()
        {
            Id = 8;
            Icon = 'M';
            IconColor = ConsoleColor.Green;
            Name = "Мимик";
            Description = "Хищное растение, что любит поживится Искателями Смерти, прикидываясь сундуком.\\ Говорят, что у него есть свой маленький секрет. Впрочем, у каждого есть свои скелеты в сундуке.";
            Special = "При ударе проглатывает ваше экипированное оружие не нанося урона, но если в руке стартовое оружие – нанесёт обычный урон, без \'кражи\'. Убив мимика, вы вернете все проглоченные им оружия.";
            Type = "Растение";
            OriginHP = Health = 15;
            OriginDmg = Damage = 6;
        }
        public override void Attack(Hero hero)
        {
            if (hero.EquippedWeapon is not Fist)
            {
                this.LootWeapons.Add(hero.EquippedWeapon);
                Core.Game.Logger.Log($"Ваша десница больше не чувствует [{hero.EquippedWeapon.Name}] ",ConsoleColor.Red);
                hero.Inventory.Weapons.Remove(hero.EquippedWeapon);
                hero.EquippedWeapon = hero.Inventory.Weapons[0];

            }
            else
                base.Attack(hero);

        }
    }
}
