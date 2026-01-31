namespace Legacy.Entities
{
    public class Entity
    {
        public char Icon { get; set; } = '0';
        public ConsoleColor IconColor { get; set; } = ConsoleColor.Green;
        public (int x, int y) Pos { get; set; }

        public virtual void Spawn((int x, int y) pos)
        {
            Pos = pos;
            FloorSession.Map[pos.y, pos.x] = Icon;
            FloorSession.Entities.Add(this);
        }
        public virtual void Death()
        {
            FloorSession.WriteNewPosition(' ', Pos);
            FloorSession.Entities.Remove(this);
        }
    }
}
