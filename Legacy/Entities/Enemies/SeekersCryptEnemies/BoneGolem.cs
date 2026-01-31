namespace Legacy.Entities.Enemies
{
    public class BoneGolem : Skeleton
    {
        public BoneGolem(decimal healthBonus, decimal damageBonus)
        {
            Id = 13;
            Icon = 'B';
            IconColor = ConsoleColor.White;
            Name = "Костяной голем";
            Type = "Нежить";
            OriginHP = 15;
            OriginDmg = 1;
            Health = OriginHP + healthBonus;
            Damage = OriginDmg + damageBonus;
            Description = "Часть команды, часть одной судьбы.\\ Редко кому удаётся увидеть воочию сие чудо костяной инженерии. Скелеты и правда забавные создания, но кто же знал, что они способны на такие проказы?";
            Special = $"Поглощает других скелетов и получает бонус к урону и ОЗ, в соотвествии со их характеристиками.\\ Костяной голем тоже является скелетом.";

        }
    }
}
