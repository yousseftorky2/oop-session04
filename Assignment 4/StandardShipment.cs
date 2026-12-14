namespace SmartDeliveryManagementSystem;
public class StandardShipment : Shipment, ITrackable, IInsurable
{
    public StandardShipment(string code, string description, decimal weight, decimal fee, DeliveryAddress destination)
        : base(code, description, weight, fee, destination) { }

    public override decimal EstimatedCost => BaseCost;

    public override void PrintShipment()
    {
        Console.WriteLine("Standard Shipment");
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Description   : {Description}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }

    public string GetTrackingStatus() => $"Shipment {TrackingCode} is Ready.";
    public decimal CalculateInsurance() => EstimatedCost * 0.05m;
}
