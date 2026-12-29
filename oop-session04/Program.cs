namespace oop_session04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 — Theoretical Questions

            #region q1
            // a) What is Abstraction in Object-Oriented Programming?
            // Abstraction is the process of hiding the implementation details and showing only the essential features of an object to the user

            // b) Why is abstraction considered one of the four pillars of OOP?
            // Reduces complexity , improves maintainability , Enhances security and Promotes flexibility and reusability

            #endregion

            #region q2 
            // a) What is the difference between an Abstract Class and an Interface?
            //  Abstract Class Can have abstract and concrete methods ,Interface Before C# 8.0: Only abstract methods. From C# 8.0: Can have default and static methods
            // Abstract Class Can have fields ,Interface Cannot have fields (only constants).
            // Can use any access modifier , Members are public by default.
            // A class can inherit one abstract class. , A class can implement multiple interfaces.
            // Can have constructors. , Cannot have constructors.

            // b) When would you choose an Interface instead of an Abstract Class?
            // to define a common behavior for unrelated classes,  to achieve loose coupling, to support multiple inheritance of type

            // c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
            // A class can inherit from only one abstract class because C# does not support multiple class inheritance.
            //A class can implement multiple interfaces because C# supports multiple interface implementation.
            #endregion

            #endregion

            #region Part 02 — Practical
            StandardShipment stSH01 = new StandardShipment("SH001", "Laptop", 3, 80, new DeliveryAddress("NewYork", "Cityville", 12345));
            ExpressShipment exSH01 = new ExpressShipment("SH002", "Mobile Phone", 2, 60, new DeliveryAddress("Los Angeles", "Hollywood", 67890), 30);
            InternationalShipment inSH01 = new InternationalShipment("SH003", "Television", 8, 120, new DeliveryAddress("London", "UK", 54321), 100, "Germany");
            DeliveryCenter center = new DeliveryCenter();
            center.AddShipment(stSH01);
            center.AddShipment(exSH01);
            center.AddShipment(inSH01);
            center.PrintAllShipments();

            DeliveryReport report = new DeliveryReport();
            Console.WriteLine();

            report.PrintShipment(stSH01);
            Console.WriteLine();

            report.PrintShipment(exSH01);
            Console.WriteLine();

            report.PrintShipment(inSH01);
            Console.WriteLine();

            report.PrintInsurance(stSH01);
            Console.WriteLine();

            report.PrintInsurance(exSH01);
            Console.WriteLine();

            report.PrintInsurance(inSH01);

            ITrackable[] trackable = [stSH01, exSH01, inSH01];

            foreach (var item in trackable)
            {
                Console.WriteLine(item.GetTrackingStatus());
                
             }
            Console.WriteLine();

            IInsurable[] insurables = [stSH01, exSH01, inSH01];

            foreach (var item in insurables)
            {
                Console.WriteLine(item.CalculateInsurance());
            }
            #endregion
        }
    }
}
