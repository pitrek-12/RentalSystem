namespace RentalSystem.Models.Equipment;

public class Projector: Equipment
{
    public int lumens { get; set; }
    public string resolution { get; set; }
    
    public Projector(string name, int lumens, string resolution)
        : base(name)
    {
        this.lumens = lumens;
        this.resolution = resolution;
    }
}