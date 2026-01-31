using Legacy.Entities.Weapons;

namespace Legacy.Entities.Enemies
{
    public class Greed : DeathSeeker
    {
        private const decimal bonusDmg = 3;
        private const decimal bonusHP = 10;
        public Greed()
        {
            Id = 4;
            IconColor = ConsoleColor.Green;
            Name = "Жадность";
            Type = "Искатель Смерти";
            OriginHP = Health = 20;
            OriginDmg = Damage = 1;
            Description = "Измученный Искатель, чью сущность, словно змей, душит смертный грех в цикле вечности. Страдалец,что сжимает свою ношу настолько сильно, что кровь хлещет с его нутра, но жажда наживы всё шепчет прибрать побольше.\\ Жадность — это яд, которым нельзя напиться.";
            Special = $"[Каждый ход]: Поглощает ваше золото. [Каждый ход]: Если поглотил золото, то получает [{bonusDmg}] единиц к урону и [{bonusHP}] единиц к ОЗ.";

            if(Core.Game.Hero.Gold > 0)
            {
                Gold += Math.Abs(0 - Core.Game.Hero.Gold);
                Core.Game.Hero.Gold -= Math.Abs(0 - Core.Game.Hero.Gold);
                Damage += bonusDmg;
                Health += bonusHP;

            }
                 
            LootWeapons.Add(new GreedDaggers());
        }
        public override void Action(Actions action)
        {
            base.Action(action);
            if (Core.Game.Hero.Gold > 0)
            {
                Gold += Math.Abs(0 - Core.Game.Hero.Gold);
                Core.Game.Hero.Gold -= Math.Abs(0 - Core.Game.Hero.Gold);
                Core.Game.Logger.Log("Ты питаешь чью-то жадность...", ConsoleColor.DarkMagenta, true);
                Damage += bonusDmg;
                Health += bonusHP;
            }
        }
    }
}
