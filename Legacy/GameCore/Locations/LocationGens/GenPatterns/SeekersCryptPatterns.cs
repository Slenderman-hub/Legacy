
namespace Legacy.Locations
{
    public class SeekersCryptPatterns
    {
        public static void TombHalls()
        {
            int gridSize = 6;
            int squareSize = GameSession.MapHeight / (gridSize * 2);

            for (int gridY = 0; gridY < gridSize; gridY++)
            {
                for (int gridX = 0; gridX < gridSize; gridX++)
                {
                    if (gridY == 1 && gridX == 1) 
                        continue;

                    int startY = GameSession.MapHeight / (gridSize + 1) * (gridY + 1) - squareSize / 2;
                    int startX = GameSession.MapWidth / (gridSize + 1) * (gridX + 1) - squareSize / 2;

                    for (int y = startY; y < startY + squareSize; y++)
                        for (int x = startX; x < startX + squareSize; x++)
                            FloorSession.Map[y, x] = ' ';
                }
            }
        }
        public static void FiveTombs()
        {
            int gridSize = 3; 
            int squareSize = GameSession.MapHeight / (gridSize * 2);

            for (int gridY = 0; gridY < gridSize; gridY++)
            {
                for (int gridX = 0; gridX < gridSize; gridX++)
                {
                    bool isCorner = (gridY == 0 && gridX == 0) || (gridY == 0 && gridX == 2) ||(gridY == 2 && gridX == 0) || (gridY == 2 && gridX == 2);
                    bool isCenter = (gridY == 1 && gridX == 1);

                    if (!isCorner && !isCenter) 
                        continue;

                    int startY = GameSession.MapHeight / (gridSize + 1) * (gridY + 1) - squareSize / 2;
                    int startX = GameSession.MapWidth / (gridSize + 1) * (gridX + 1) - squareSize / 2;

                    for (int y = startY; y < startY + squareSize; y++)
                        for (int x = startX; x < startX + squareSize; x++)
                            FloorSession.Map[y, x] = ' ';
                }
            }
        }
        public static void Graveyard()
        {
            int rectHeight = 3;
            int rectWidth = 2;
            int spacing = 5;

            int stepX = rectWidth + spacing;
            int stepY = rectHeight + spacing;

            for (int startY = 0; startY < GameSession.MapHeight; startY += stepY)
            {
                for (int startX = 0; startX < GameSession.MapWidth; startX += stepX)
                {
                    int endY = Math.Min(startY + rectHeight, GameSession.MapHeight);
                    int endX = Math.Min(startX + rectWidth, GameSession.MapWidth);

                    for (int y = startY; y < endY; y++)
                        for (int x = startX; x < endX; x++)
                            FloorSession.Map[y, x] = ' ';
                }
            }
        }
        public static void Necropolis()
        {
            int rectHeight = 10;
            int rectWidth = 2;
            int spacing = 5;
            int stepX = rectWidth + spacing;
            int stepY = rectHeight + spacing;


            int countX = (GameSession.MapWidth + spacing) / stepX;
            int countY = (GameSession.MapHeight + spacing) / stepY;

            int offsetX = (GameSession.MapWidth - (countX * stepX - spacing)) / 2;
            int offsetY = (GameSession.MapHeight - (countY * stepY - spacing)) / 2;

            for (int gridY = 0; gridY < countY; gridY++)
            {
                for (int gridX = 0; gridX < countX; gridX++)
                {
                    int startY = offsetY + gridY * stepY;
                    int startX = offsetX + gridX * stepX;

                    for (int y = startY; y < startY + rectHeight && y < GameSession.MapHeight; y++)
                    {
                        for (int x = startX; x < startX + rectWidth && x < GameSession.MapWidth; x++)
                        {
                            FloorSession.Map[y, x] = ' ';
                        }
                    }
                }
            }
        }

        public static (int x, int y) NecromancerBossRoom()
        {
            TombHalls();
            int grid = 9;
            for (int i = GameSession.MapHeight/2 - grid; i < GameSession.MapHeight / 2 + grid; i++)
                for (int j = GameSession.MapWidth/ 2 - grid; j < GameSession.MapWidth / 2 + grid; j++)
                    FloorSession.Map[i, j] = ' ';
            return (GameSession.MapWidth / 2, GameSession.MapHeight/2);
        }


    }
}
