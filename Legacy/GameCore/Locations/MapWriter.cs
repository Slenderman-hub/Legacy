
namespace Legacy
{
    public static class MapWriter
    {
        public static HashSet<Char> WallIcons { get; private set; } = ['|', '│', '─', '└', '┘', '┌', '┐', '├', '┤', '┬', '┴', '┼', '┴', '┬', '┤', '├'];
        public static void GenerateMap()
        {
            FloorSession.Map = new char[GameSession.MapHeight, GameSession.MapWidth];

            for (int y = 0; y < GameSession.MapHeight; y++)
            {
                for (int x = 0; x < GameSession.MapWidth; x++)
                {
                    FloorSession.Map[y, x] = '|';
                }
            }

            Core.Game.Location.LocationGen.GenerateLocation();
        }
    }
        

}

