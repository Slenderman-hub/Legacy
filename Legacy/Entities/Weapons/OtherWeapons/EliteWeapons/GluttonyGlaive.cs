using Legacy.Entities.Enemies;

namespace Legacy.Entities.Weapons
{
    public class GluttonyGlaive : Weapon, IPostSpecial, IPreSpecial
    {
        private const int bonusHP = 1;
        private bool _buff = false;
        public GluttonyGlaive()
        {
            Name = "Глефа Чревоугодия";
            OriginDmg = Damage = 4;
            Description = "Забудь о голодных муках вечности, забудь о ненасытных поисках, ты можешь пировать, пока душа не откажет!\\ Ненасытность оружия сулит призрачный покой, но тяжесть греха будет терзать ваш разум, покуда вы не потеряетесь во лжи...";
            Special = $"При первом применении ваше максимальное здоровье падает до [1]. Далее, за каждое убийство врага этим оружием, вы его увеличиваете на [{bonusHP}] единиц.";
            InventoryColor = ConsoleColor.Yellow;

        }
        public void PreCast(Hero hero, Enemy enemy)
        {
            if (!_buff)
            {
                _buff = true;
                hero.MaxHealth = 1;
                hero.Health = 1;
            }
        }

        public void PostCast(Hero hero, Enemy enemy)
        {
            if(enemy.Health <= 0)
                hero.MaxHealth += bonusHP;
        }

    }
}
