namespace SmartDeliveryManagementSystem;
public class PriorityInternationalShipment : InternationalShipment
{
    public PriorityInternationalShipment(string code, string description, decimal weight, decimal fee,
        DeliveryAddress destination, string country, decimal customsFee)
        : base(code, description, weight, fee, destination, country, customsFee) { }
    public sealed override string GenerateCustomsReport()
        => $"PRIORITY CUSTOMS REPORT: {TrackingCode} - {DestinationCountry}";
}
