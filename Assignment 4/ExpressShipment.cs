namespace SmartDeliveryManagementSystem;
public class ExpressShipment : Shipment, ITrackable, IInsurable
{
    public decimal ExtraFee { get; set; }
    public ExpressShipment(string code, string description, decimal weight, decimal fee, DeliveryAddress destination, decimal extraFee)
        : base(code, description, weight, fee, destination)
    { if (extraFee < 0) throw new ArgumentException("Extra fee cannot be negative."); ExtraFee = extraFee; }

    public override decimal EstimatedCost => BaseCost + ExtraFee;

    public override void PrintShipment()
    {
        Console.WriteLine("Express Shipment");
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }

    public string GetTrackingStatus() => $"Shipment {TrackingCode} is Out for Delivery.";
    public decimal CalculateInsurance() => EstimatedCost * 0.08m;
}
