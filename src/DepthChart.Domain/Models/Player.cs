namespace DepthChart.Domain.Models;

public class Player
{
    public int Id { get; set; }
    public int Number { get; set; }
    public string Name { get; set; } = string.Empty;

    public Player() { }

    public Player(int id, string name, int number)
    {
        Id = id;
        Name = name;
        Number = number;
    }
}
