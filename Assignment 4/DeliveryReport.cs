namespace SmartDeliveryManagementSystem;
// works with any class that implements the interface
public static class DeliveryReport
{
    public static void PrintShipment(ITrackable shipment)
    {
        if (shipment != null) Console.WriteLine(shipment.GetTrackingStatus());
    }

    public static void PrintInsurance(IInsurable shipment)
    {
        if (shipment == null) return;
        // "StandardShipment" becomes "Standard Shipment"
        string name = shipment.GetType().Name.Replace("Shipment", " Shipment");
        Console.WriteLine($"{name} Insurance : {shipment.CalculateInsurance():F2} EGP");
    }
}
