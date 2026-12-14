namespace SmartDeliveryManagementSystem;
// abstract, so we can't make a Shipment object directly
public abstract class Shipment
{
    private string _trackingCode;
    private string _description;
    private decimal _weight;
    private decimal _deliveryFee;
    private DeliveryAddress _destination;
    public string TrackingCode => _trackingCode;
    public string Description { get => _description; set { if (!string.IsNullOrWhiteSpace(value)) _description = value; } }
    public decimal Weight { get => _weight; set { if (value > 0) _weight = value; } }
    public decimal DeliveryFee { get => _deliveryFee; private set { if (value > 0) _deliveryFee = value; } }
    public DeliveryAddress Destination { get => _destination; set => _destination = value; }

    // this part of the cost is the same for all types
    protected decimal BaseCost => DeliveryFee + Weight * 5m;

    // every shipment type writes its own version of these
    public abstract decimal EstimatedCost { get; }
    public abstract void PrintShipment();

    protected Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
    {
        if (string.IsNullOrWhiteSpace(trackingCode) || string.IsNullOrWhiteSpace(description) || weight <= 0 || deliveryFee <= 0)
            throw new ArgumentException("Invalid shipment data.");
        _trackingCode = trackingCode; _description = description; _weight = weight;
        _deliveryFee = deliveryFee; _destination = destination;
    }
    public void UpdateDeliveryFee(decimal newFee) { if (newFee > 0) DeliveryFee = newFee; }
    public void UpdateWeight(decimal newWeight) { if (newWeight > 0) Weight = newWeight; }
    public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
    { if (newWeight > 0 && extraPackingWeight >= 0) Weight = newWeight + extraPackingWeight; }
}
