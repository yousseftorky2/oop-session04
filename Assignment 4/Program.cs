using SmartDeliveryManagementSystem;

Driver driver = new Driver(1, "Ahmed Mohamed", "01000000000");
DeliveryCenter center = new DeliveryCenter();
center.Driver = driver;
DeliveryAddress address = new DeliveryAddress("Cairo", "Tahrir Street", 15);

// a, b, c) create one shipment of each type
StandardShipment standard = new StandardShipment("SH001", "Laptop", 3m, 80m, address);
ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2m, 60m, address, 30m);
InternationalShipment international = new InternationalShipment("SH003", "Television", 8m, 120m, address, "Germany", 100m);

// d) add them to the delivery center
center.AddShipment(standard);
center.AddShipment(express);
center.AddShipment(international);

// e) print all shipments
center.PrintAllShipments();

// f) print tracking status
Console.WriteLine("==========================================");
Console.WriteLine("Tracking Status");
center.PrintTrackingStatuses();

// g) print insurance
Console.WriteLine("==========================================");
Console.WriteLine("Insurance");
DeliveryReport.PrintInsurance(standard);
DeliveryReport.PrintInsurance(express);
DeliveryReport.PrintInsurance(international);
Console.WriteLine("==========================================");
Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");

// h) ITrackable array
Console.WriteLine("==========================================");
Console.WriteLine("Tracking Status Using ITrackable[]");
ITrackable[] trackables = { standard, express, international };
foreach (ITrackable trackable in trackables) DeliveryReport.PrintShipment(trackable);

// i) IInsurable array
Console.WriteLine("==========================================");
Console.WriteLine("Insurance Using IInsurable[]");
IInsurable[] insurables = { standard, express, international };
foreach (IInsurable insurable in insurables) DeliveryReport.PrintInsurance(insurable);

// old code from assignment 3
Console.WriteLine("==========================================");
Console.WriteLine($"Driver : {center.Driver.FullName}");
Console.WriteLine("Printing Using DeliveryHelper...");
DeliveryHelper.PrintShipmentDetails(standard);
Console.WriteLine("Standard Shipment Printed Successfully.");
DeliveryHelper.PrintShipmentDetails(express);
Console.WriteLine("Express Shipment Printed Successfully.");
DeliveryHelper.PrintShipmentDetails(international);
Console.WriteLine("International Shipment Printed Successfully.");

Console.WriteLine("==========================================");
Console.WriteLine("Updating Weight...");
Console.WriteLine($"Original Weight : {standard.Weight} KG");
standard.UpdateWeight(5m);
Console.WriteLine($"Updated Weight : {standard.Weight} KG");
standard.UpdateWeight(5m, 0.5m);
Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG");

Console.WriteLine("==========================================");
Console.WriteLine("Printing Using Shipment[]...");
Shipment[] shipments = { standard, express, international };
foreach (Shipment shipment in shipments) shipment.PrintShipment();

// sealed method example
PriorityInternationalShipment priority =
    new PriorityInternationalShipment("SH004", "Camera", 2m, 90m, address, "France", 40m);
Console.WriteLine(priority.GenerateCustomsReport());

// sealed class example
CompletedShipment completed = new CompletedShipment("SH005", "Keyboard", 1m, 40m, address);
Console.WriteLine("Completed shipment created.");
