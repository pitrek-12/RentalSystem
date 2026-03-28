namespace RentalSystem.Models.Equipment;

public class Laptop : Equipment
{
    public int ramGb { get; set; }
    public String processor { get; set; }

    public Laptop(string name, int ramGb, string processor)
        : base(name)
    {
        this.ramGb = ramGb;
        this.processor = processor;
    }
}


