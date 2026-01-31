using Legacy.LocationGens;
using Legacy.Locations.LocationGens;

namespace Legacy
{
    public class Location
    {
        public ConsoleColor WallColor { get; protected set; }
        public ConsoleColor BackGroundColor { get; protected set; }
        public ConsoleColor UIColor { get; protected set; }

        public string Name { get; protected set; } = string.Empty;

        public int MaxLevel { get; protected set; }
        public int Tier { get; protected set; }
        public int Level { get; set; }

        public (int x, int y) HeroStartPos = (1, 1);
        public Gen LocationGen { get; protected set; }

        public LocationOst Ost { get; set; } = new LocationOst("", "");

        public class LocationOst(string main, string boss)
        {
            public string Main { get; private set; } = main;
            public string Boss { get; private set; } = boss;
        }

    }
    public class SeekersCrypt : Location
    {
        public SeekersCrypt()
        {
            WallColor = ConsoleColor.DarkGray;
            BackGroundColor = ConsoleColor.Black;
            UIColor = ConsoleColor.Gray;
            Name = "Склеп Искателей";
            LocationGen = new SeekersCryptGen();
            MaxLevel = 5;
            Level = 1;
            Tier = 1;
            Ost = new LocationOst("SeekersCrypt.mp3", "SeekersCryptBoss.mp3");
            
        }
    }
}
