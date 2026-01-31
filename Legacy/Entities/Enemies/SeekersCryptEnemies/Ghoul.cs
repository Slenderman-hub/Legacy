namespace Legacy.Entities.Enemies
{
    public class Ghoul : Enemy
    {
        public Ghoul()
        {
            Id = 10;
            Icon = 'G';
            IconColor = ConsoleColor.DarkGreen;
            Name = "Гуль";
            Type = "Нежить";
            OriginHP = Health = 3;
            OriginDmg = Damage = 5;
            Description = "Жалкое, мерзкое, но быстрое создание. Многие бы сказали, что таким – заслуженно страдать под влиянием вечности. Вот только сознания у таких существ не имеется, оттого вечные скитания им только вдоволь.\\ Правда, отсутствие мыслительных процессов — не такой уж и дар. Особенно в условиях набирающей популярности – некромантии";
            Special = $"Выполняет любой ход дважды.";

        }
        public override void Action(Actions action)
        {
            base.Action(action);
            base.Action(action);
        }
    }
}
