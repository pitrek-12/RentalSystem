namespace RentalSystem.Models.Equipment;

public class Camera : Equipment
{
    public int megapixels { get; set; }
    public bool hasVideo { get; set; }

    public Camera(string name, int megapixels, bool hasVideo)
        : base(name)
    {
        this.megapixels = megapixels;
        this.hasVideo = hasVideo;
    }
    
}