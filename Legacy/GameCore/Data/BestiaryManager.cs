using Legacy.Entities.Enemies;
using System.Text.Json;

namespace Legacy
{
    public class BestiaryManager
    {
        private const int TotalEnemies = 100;
        private readonly string _path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "LegacyData", "Bestiary.json");
        private List<Enemy> _foundEnemies { get; set; } = new List<Enemy>();
        private List<Enemy> _bestiary { get; set; } = new List<Enemy>();


        public List<Enemy> Get()
        {
            _bestiary = new List<Enemy>(TotalEnemies);
            for (int i = 0; i < TotalEnemies; i++)
            {
                _bestiary.Add(new Unknown(i + 1));
            }
            Queue<Enemy> foundEnemies = new Queue<Enemy>(_foundEnemies.OrderBy(e => e.Id));
            for (int i = 1; i <= TotalEnemies; i++)
            {
                if (foundEnemies.Count > 0 && i == foundEnemies.Peek().Id)
                    _bestiary[i - 1] = foundEnemies.Dequeue();
            }
            return _bestiary;
        }
        public void TryAddToBestiary(Enemy enemy)
        {
            Enemy compare = _foundEnemies.FirstOrDefault(e => e.Id == enemy.Id);
            if (compare is null)
            {
                _foundEnemies.Add(enemy);
                Core.Game.Logger.Log($"Добавлена информация о противнике [{enemy.Name}].",ConsoleColor.DarkMagenta);
                SoundPlayer.Play("Achievement.mp3");
            }
        }
        public BestiaryManager() => Load();
        private void Load()
        {
            if (!File.Exists(_path))
                return;

            string json = File.ReadAllText(_path);
            _foundEnemies = JsonSerializer.Deserialize<List<Enemy>>(json);

        }
        public void Save()
        {
            string json = JsonSerializer.Serialize(_foundEnemies);

            if (!Directory.Exists(Path.GetDirectoryName(_path)))
                Directory.CreateDirectory(Path.GetDirectoryName(_path));

            File.WriteAllText(_path, json);
        }
    }
}
