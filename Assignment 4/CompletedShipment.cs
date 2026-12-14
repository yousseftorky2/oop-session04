namespace SmartDeliveryManagementSystem;
// sealed, so no class can inherit from it
public sealed class CompletedShipment : Shipment, ITrackable, IInsurable
{
    public CompletedShipment(string code, string description, decimal weight, decimal fee, DeliveryAddress destination)
        : base(code, description, weight, fee, destination) { }

    public override decimal EstimatedCost => BaseCost;

    public override void PrintShipment()
    {
        Console.WriteLine("Completed Shipment");
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Description   : {Description}");
        Console.WriteLine($"Weight        : {Weight} KG");
        Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        Console.WriteLine("Status        : Completed");
    }

    public string GetTrackingStatus() => $"Shipment {TrackingCode} has been Delivered.";
    // no rate given for this type, so I used 5% like standard
    public decimal CalculateInsurance() => EstimatedCost * 0.05m;
}
