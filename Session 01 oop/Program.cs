namespace Session_01_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Theoretical Questions

            #region Question 01

            // A) When a DeliveryAddress variable struct is copied into another variable, a copy of its values is created because a struct is a Value Type
            //B) The reference is copied, not a new copy of the object is created.

            #endregion

            #region Question 02

            // A) Public fields , No data validation , No data protection
            // B) Private fields protect data from direct access, while public properties allow controlled access, data validation, and modification using `get` and `set`.
            #endregion



            #endregion

            #region Copying the struct

            DeliveryAddress address1 = new DeliveryAddress("Mansoura", "El Galaa Street", 234);    // Creating a struct instance

            DeliveryAddress address2 = address1;   // Copying the struct

            address2.city = "Cairo";   // Modifying the copy
            address2.street = "El Tahrir Street";
            address2.BuildingNumber = 567;

            Console.WriteLine("Original Address:");
            Console.WriteLine(address1.GetFullAddress());

            Console.WriteLine("\nModified Address:");
            Console.WriteLine(address2.GetFullAddress());

            #endregion

            
            DeliveryCenter center = new DeliveryCenter();  // Create DeliveryCenter

            
            for (int i = 0; i < 3; i++)    //  Read data for three shipments
            {
                Console.WriteLine($"\nEnter Shipment {i + 1} Information:");

                Console.Write("Tracking Code: ");
                string trackingCode = Console.ReadLine();

                
                Console.Write("Description: ");
                string description = Console.ReadLine();

                Console.Write("Weight: ");
                decimal weight = decimal.Parse(Console.ReadLine());

                
                Console.Write("Delivery Fee: ");
                decimal deliveryFee = decimal.Parse(Console.ReadLine());

                Console.Write("City: ");
                string city = Console.ReadLine();

                Console.Write("Street: ");
                string street = Console.ReadLine();

                Console.Write("Building Number: ");
                int buildingNumber = int.Parse(Console.ReadLine());

                DeliveryAddress address =
                    new DeliveryAddress(city, street, buildingNumber);

                // c) Create Shipment and add it
                Shipment shipment = new Shipment(
                    trackingCode,
                    description,
                    weight,
                    deliveryFee,
                    address
                );

                bool added = center.AddShipment(shipment);

                Console.WriteLine(added
                    ? "Shipment added successfully."
                    : "Delivery Center is full.");
            }

            // d) Print shipments using integer indexer
            Console.WriteLine("\nAll Shipments:");

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\nShipment {i + 1}:");
                center[i].PrintShipment();
            }

            // e) Ask for tracking code
            Console.Write("\nEnter Tracking Code to search: ");
            string searchCode = Console.ReadLine();

            // f) Search using string indexer
            Shipment searchedShipment = center[searchCode];

            // g) Print result
            if (!string.IsNullOrWhiteSpace(searchedShipment.TrackingCode))
            {
                Console.WriteLine("\nShipment Found:");
                searchedShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            // h) Demonstrate DeliveryAddress struct copy behavior
            Console.WriteLine("\nStruct Copy Demonstration:");

            DeliveryAddress originalAddress = center[0].Destination;

            DeliveryAddress copiedAddress = originalAddress;

            Console.WriteLine("Original Address:");
            Console.WriteLine(originalAddress.GetFullAddress());

            copiedAddress.city = "Alexandria";

            Console.WriteLine("\nCopied Address After Modification:");
            Console.WriteLine(copiedAddress.GetFullAddress());

            Console.WriteLine("\nOriginal Address After Modification:");
            Console.WriteLine(originalAddress.GetFullAddress());





        }
    }
}
