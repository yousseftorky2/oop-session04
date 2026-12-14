namespace SmartDeliveryManagementSystem;
public class InternationalShipment : Shipment, ITrackable, IInsurable
{
    public string DestinationCountry { get; set; }
    public decimal CustomsFee { get; set; }
    public InternationalShipment(string code, string description, decimal weight, decimal fee,
        DeliveryAddress destination, string country, decimal customsFee)
        : base(code, description, weight, fee, destination)
    {
        if (string.IsNullOrWhiteSpace(country) || customsFee < 0) throw new ArgumentException("Invalid international shipment data.");
        DestinationCountry = country; CustomsFee = customsFee;
    }

    public override decimal EstimatedCost => BaseCost + CustomsFee;
    public virtual string GenerateCustomsReport() => $"Customs report for {TrackingCode} - {DestinationCountry}";

    public override void PrintShipment()
    {
        Console.WriteLine("International Shipment");
        Console.WriteLine($"Tracking Code       : {TrackingCode}");
        Console.WriteLine($"Destination Country : {DestinationCountry}");
        Console.WriteLine($"Estimated Cost      : {EstimatedCost} EGP");
    }

    public string GetTrackingStatus() => $"Shipment {TrackingCode} has been Delivered.";
    public decimal CalculateInsurance() => EstimatedCost * 0.12m;
}
