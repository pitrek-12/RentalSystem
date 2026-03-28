namespace RentalSystem.Services;

public class ReportService
{
    private RentalService _rentalService;

    public ReportService(RentalService rentalService)
    {
        _rentalService = rentalService;
    }

    public void ShowSummary()
    {
        Console.WriteLine("=== REPORT ===");
        
        
    }
}