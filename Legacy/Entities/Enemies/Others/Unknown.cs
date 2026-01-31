namespace Legacy.Entities.Enemies
{
    public class Unknown : Enemy
    {
        public Unknown(int id)
        {
            Id = id;
            Icon = '?';
            IconColor = ConsoleColor.White;
            Name = "???";
            Description = "Еще не все тайны королевства раскрыты.";
            Special = string.Empty;
            Type = "Неизвестно";
        }
    }
}
