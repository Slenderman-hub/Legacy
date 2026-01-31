using Legacy.Entities.Weapons;

namespace Legacy.Entities.Enemies
{
    public class Grief : DeathSeeker
    {
        private decimal _lastHp;
        public Grief()
        {
            Id = 5;
            IconColor = ConsoleColor.Cyan;
            Name = "Горе";
            Type = "Искатель Смерти";
            OriginHP = Health = 60;
            OriginDmg = Damage = 1;
            Description = "Осознание своего вечного мучения пронзило эту ранимую душу — резко и остро.\\ Искатель зациклился на своей печали так глубоко, что она стала его солнцем.";
            Special = $"Каждый полученный удар увеличивает его урон на такую же величину повреждения.";

            LootWeapons.Add(new GriefTrident());
            _lastHp = OriginDmg;

        }

        public override void Action(Actions action)
        {
            if(_lastHp > Health)
            {
                Damage = (_lastHp - Health);
                _lastHp = Health;
                Core.Game.Logger.Log("Кто-то ужасно горюет...", ConsoleColor.DarkMagenta, true);
            }
            base.Action(action);
        }
    }
}
