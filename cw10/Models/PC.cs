namespace cw10.Models;

public class PC
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public double Weight { get; set; }
    public int Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock { get; set; }

    // tabela posredniczaca do wiele-wiele
    public ICollection<PCComponent> PCComponents { get; set; } = new List<PCComponent>();
}