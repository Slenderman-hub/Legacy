using Legacy.Entities.Weapons;

namespace Legacy.Entities.Enemies
{
    public class Sloth : DeathSeeker
    {
        private const int stagger = 3;
        private bool _buff = false;
        public Sloth()
        {
            Id = 6;
            IconColor = ConsoleColor.DarkBlue;
            Name = "Уныние";
            Type = "Искатель Смерти";
            OriginHP = Health = 60;
            OriginDmg = Damage = 10;
            Description = "Очередной Искатель Смерти обречённый пасть жертвой смертного греха.\\ Задумавшись на очередном перекрёстке вечности и незаметно погрузившись в трясину собственных размышлений, он так и не сумел найти обратной тропы.\\ Даже [её] шёпот уже не напомнит ему о цели, которую он бесследно уронил в эту тину.";
            Special = $"[Раз в 2 хода]: получает [{stagger}] единиц ошеломления.";

            LootWeapons.Add(new SlothHammer());
        }
        public override void Action(Actions action)
        {
            if (_buff)
            {
                _buff = false;
                Stagger += stagger;
            }
            else
                _buff = true;

            base.Action(action);
        }
    }
}
