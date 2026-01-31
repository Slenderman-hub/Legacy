namespace Legacy.Entities.Enemies
{
    public class FleshGolem : Enemy
    {
        private bool _IsAggressive = false;
        private int _staggerEffect = 1;
        public FleshGolem()
        {
            Id = 11;
            Icon = 'M';
            IconColor = ConsoleColor.Red;
            Name = "Мясной голем";
            Type = "Нежить";
            OriginHP = Health = 50;
            OriginDmg = Damage = 7;
            Description = "Ну как можно не любить этого парнишу? Его шаги сотрясают стены этого склепа, но его душа чиста и благородна!\\ Любопытство часто берет верх, поэтому он любит пошлёпать случайных прохожих. Однако, если вам такое не по душе... Души у вас не останется.";
            Special = $"В мирном состоянии не наносит урон, а шлепает вас оглушая на [{_staggerEffect}]. Если он получит повреждение (от любого источника), то перейдет в агрессивное состояние и будет наносить [{Damage}] урона – без оглушения.";

        }
        public override void Action(Actions action)
        {
            if (Health < OriginHP)
            {
                _IsAggressive = true;
                IconColor = ConsoleColor.DarkRed;
            }
            base.Action(action);
        }
        public override void Attack(Hero hero)
        {
            if(_IsAggressive)
                base.Attack(hero);
            else
            {
                hero.Stagger += _staggerEffect;
                Core.Game.Logger.Log($"[{Name}] шлёпнул вас", ConsoleColor.Cyan);
            }
        }

    }
}
