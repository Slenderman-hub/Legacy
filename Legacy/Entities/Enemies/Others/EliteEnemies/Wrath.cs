using Legacy.Entities.Weapons;

namespace Legacy.Entities.Enemies
{
    public class Wrath : DeathSeeker
    {
        private const decimal bonusDamage = 0.1m;
        public Wrath()
        {
            Id = 7;
            IconColor = ConsoleColor.DarkYellow;
            Name = "Гнев";
            Type = "Искатель Смерти";
            OriginHP = Health = 60;
            OriginDmg = Damage = 0;
            Description = "Обезумевший Искатель, в чьей душе воспылало пламя смертного греха. С каждой секундой его страдания всё сильнее, а огонь — всё ярче. Настоящий гнев, закольцованный в своих мучениях. Он сожжёт всё, даже если сам догорит до пепла...";
            Special = $"С каждым ходом, урон растет на [{bonusDamage}].";

            LootWeapons.Add(new WrathClaws());
        }
        public override void Action(Actions action)
        {
            base.Action(action);
            Damage += bonusDamage;
        }
    }
}
