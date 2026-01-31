namespace Legacy.Entities
{
    public class Passage : Entity
    {
        private Location NextLocation = null;
        public Passage()
        {
            Icon = '@';
            IconColor = ConsoleColor.DarkBlue;
        }
        public Passage(Location location, ConsoleColor iconColor) : this()
        {
            NextLocation = location;
            IconColor = iconColor;
        }
        public void Go()
        {
            base.Death();

            FloorSession.FloorIsRunning = false;
            if (NextLocation is null)
                Core.Game.Location.Level++;
            else
                Core.Game.Location = NextLocation;


            decimal last = Core.Game.Hero.MaxHealth;
            if (Core.Game.Hero.Gold > 0)
                Core.Game.Hero.MaxHealth += Core.Game.Hero.Gold / 100;
            if (last != Core.Game.Hero.MaxHealth)
                Core.Game.Hero.Gold -= (int)((Core.Game.Hero.MaxHealth - last) * 100);

            Core.Game.Hero.Pos = Core.Game.Location.HeroStartPos;
            Core.Game.Hero.LastPos = (-1, -1);
            Core.Game.Logger.Clear();
            SoundPlayer.Play("Portal.mp3");
        }

    }
}
