namespace Assignment5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region  Question 1
              // a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
            // b) What happens when a Customer variable is copied into another variable and one variable modifies the object?

           // a) DeliveryAddress ده struct يعني Value Type.
             // لما ننسخه في متغير تاني (a2 = a1)، C# بتنسخ البيانات نفسها
            // في المتغير الجديد (Copy by Value).
            // فلما نعدّل على النسخة (a2)، التعديل بيحصل فيها بس،
            // والمتغير الأصلي (a1) مبيتأثرش وبيفضل زي ما هو.


            // b) Customer ده class يعني Reference Type.
            // لما ننسخه في متغير تاني (c2 = c1)، اللي بيتنسخ هو الـ Reference
             // مش نسخة جديدة من الـ object نفسه.
            // فالاتنين بيشاوروا على نفس الـ object، وأي تعديل على بياناته

            #endregion

            #region  Question 2

            // a) Identify at least three problems with this design from an encapsulation perspective.
             // b) How can private fields and public properties improve this design

            // a) مشاكل ال Encapsulation:
             // 1- مفيش Validation: ممكن نحط قيم غلط زي Weight = -5 أو Description فاضية.
            // 2- مفيش Access Control: أي حد يقدر يقرأ ويعدّل الـ public fields مباشرة.
             // 3- مفيش Data Hiding: البيانات الداخلية مكشوفة، وده بيصعّب التعديل مستقبلاً.

             // b) تحسين التصميم باستخدام private fields و public properties:
            // 1- Validation: نتحقق من القيم في set قبل تخزينها ونرفض القيم الغلط.
             // 2- Access Control: نتحكم في القراءة والتعديل باستخدام get و set، زي get بس أو private set.
            // 3- Data Hiding: نقدر نضيف شروط أو نحسب قيم زي EstimatedCost من غير ما نأثر على الكود الخارجي.


            #endregion

            #region Question 6

            // a. Create a DeliveryCenter
            DeliveryCenter center = new DeliveryCenter();

            // b . c. Read data for three shipments, create each Shipment, and add it to DeliveryCenter
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"Enter Shipment {i} Data");

                bool isValid;

                string trackingCode;
                do
                {
                    Console.Write("Tracking Code: ");
                    trackingCode = Console.ReadLine() ?? "";
                    isValid = !string.IsNullOrWhiteSpace(trackingCode);
                } while (!isValid);

                string description;
                do
                {
                    Console.Write("Description: ");
                    description = Console.ReadLine() ?? "";
                    isValid = !string.IsNullOrWhiteSpace(description);
                } while (!isValid);

                double weight;
                do
                {
                    Console.Write("Weight: ");
                    isValid = double.TryParse(Console.ReadLine(), out weight);
                } while (!isValid || weight <= 0);

                decimal deliveryFee;
                do
                {
                    Console.Write("Delivery Fee: ");
                    isValid = decimal.TryParse(Console.ReadLine(), out deliveryFee);
                } while (!isValid || deliveryFee <= 0);

                string city;
                do
                {
                    Console.Write("City: ");
                    city = Console.ReadLine() ?? "";
                    isValid = !string.IsNullOrWhiteSpace(city);
                } while (!isValid);

                string street;
                do
                {
                    Console.Write("Street: ");
                    street = Console.ReadLine() ?? "";
                    isValid = !string.IsNullOrWhiteSpace(street);
                } while (!isValid);

                int buildingNumber;
                do
                {
                    Console.Write("Building Number: ");
                    isValid = int.TryParse(Console.ReadLine(), out buildingNumber);
                } while (!isValid || buildingNumber <= 0);

                DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);
                Shipment shipment = new Shipment(trackingCode, description, weight, deliveryFee, address);

                bool added = center.AddShipment(shipment);
               if (added)
                {
                    Console.WriteLine("Shipment added successfully.");
                }
                 else
                {
                    Console.WriteLine("Delivery center is full.");
                }

                Console.WriteLine();
            }

            //  d و f حضرتك لاغيهم
            // و e و g معتمدين على البحث في f فاانا سيبتهم


            // h. Demonstrate the DeliveryAddress struct copy behavior

               Console.WriteLine("--- Struct Copy Test ---");
             DeliveryAddress originalAddress = new DeliveryAddress("Dakahlia", "Mansoura Street", 50);
           DeliveryAddress copiedAddress = originalAddress;

             copiedAddress.BuildingNumber = 12;
           copiedAddress.Street = "Hay El-Gamaa Street";

              Console.WriteLine($"Original Address: {originalAddress.GetFullAddress()}");
            Console.WriteLine($"Copied Address: {copiedAddress.GetFullAddress()}");

            #endregion

        }
    }
}
