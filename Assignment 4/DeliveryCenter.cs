namespace SmartDeliveryManagementSystem;
public class DeliveryCenter
{
    private readonly Shipment[] _shipments = new Shipment[20];
    private int _count;
    // Aggregation: Driver can exist independently from DeliveryCenter.
    public Driver Driver { get; set; }
    public DeliveryCenter(Driver driver = null) { Driver = driver; }
    public Shipment this[int index]
    {
        get => index >= 0 && index < _count ? _shipments[index] : null;
        set { if (index >= 0 && index < _count && value != null) _shipments[index] = value; }
    }
    public Shipment this[string code]
    {
        get
        {
            for (int i = 0; i < _count; i++)
                if (string.Equals(_shipments[i].TrackingCode, code, StringComparison.OrdinalIgnoreCase)) return _shipments[i];
            return null;
        }
    }
    public bool AddShipment(Shipment shipment)
    {
        if (shipment == null || _count == _shipments.Length) return false;
        _shipments[_count++] = shipment; return true;
    }
    public bool RemoveShipment(string code)
    {
        for (int i = 0; i < _count; i++)
            if (string.Equals(_shipments[i].TrackingCode, code, StringComparison.OrdinalIgnoreCase))
            {
                for (int j = i; j < _count - 1; j++) _shipments[j] = _shipments[j + 1];
                _shipments[--_count] = null; return true;
            }
        return false;
    }
    public void PrintAllShipments()
    {
        Console.WriteLine("==========================================");
        Console.WriteLine("Delivery Center");
        Console.WriteLine("==========================================");
        for (int i = 0; i < _count; i++)
        {
            if (i > 0) Console.WriteLine("------------------------------------------");
            // Dynamic binding calls the correct override at runtime.
            _shipments[i].PrintShipment();
        }
    }
    public void PrintTrackingStatuses()
    {
        for (int i = 0; i < _count; i++)
            if (_shipments[i] is ITrackable trackable)
                DeliveryReport.PrintShipment(trackable);
    }
}
