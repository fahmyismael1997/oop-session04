using System.Drawing;
using System.Threading.Channels;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace oop_session04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 — Theoretical Questions

            #region Question 1
            /*Q1  Abstraction 
              a)  What is Abstraction in Object-Oriented Programming?
            
            //Abstraction is hiding the implementation of method and any chiled it must implemented this method

              b)  Why is abstraction considered one of the four pillars of OOP?
            
            //becuase by abstraction i can make design the system and i dont care the implementation how make
            //help at mentan ,Resubalty,hide the complex and implementation
             
             */
            #endregion

            #region Queastion 2
            /*Q2  Abstract Classes vs. Interfaces 
              a)  What is the difference between an Abstract Class and an Interface?
            
            //Abstract class allow any thing about normale class but can't make instead of this class,have normal method and abstract method
            //Interface have a behiver ,and const variable only

              b)  When would you choose an Interface instead of an Abstract Class?
            
            // choose Abstract class when i need make a shared about field and behave with Inheritance .
            //choose interfase when i need make implemented with different classes without inheritance.
            
            c)  Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
             //no cant make multiple abstract classes
             //yes , can make multiple implement interface 
             */
            #endregion
            #endregion


            #region MyRegion
            //a.Create one StandardShipment.
            StandardShipment standardShipment = new StandardShipment("SH001", "Laptop", 10, 20);
            //b.Create one ExpressShipment.
            ExpressShipment expressShipment = new ExpressShipment("SH002", "Mobile phone", 3, 10, 30);
            //c.Create one InternationalShipment.
            InternationalShipment internationalShipment = new InternationalShipment("SH003", "Tv", 15, 20,"Germany", 40);
            //d.Add all shipments to the DeliveryCenter.
            DeliveryCenter centerShipment = new DeliveryCenter();
            //e.Print all shipment details. 
            centerShipment.AddShipment(standardShipment);
            centerShipment.AddShipment(expressShipment);
            centerShipment.AddShipment(internationalShipment);

            centerShipment.PrintAllShipment();
            //f.Print the tracking status of every shipment.
            centerShipment.PrintTrackingStatuses();
            //g.Print the insurance cost of every shipment.
            centerShipment.PrintCalulateInsurance();
            //h.Store the shipment objects in an ITrackable[] array and print their tracking statuses. 
            ITrackable[] trackables =
            {standardShipment
            ,expressShipment
            ,internationalShipment
            };

            Console.WriteLine("\n\n==================================\ntracking statuses by ITrackable[] array\n==================================\n");
            foreach (ITrackable item in trackables)
            {
                Console.WriteLine($"Shipment {((Shipment)item).TrackingCode} is {item.GetTrackingStatus()}");
             
            }

            //i.Store the shipment objects in an IInsurable[] array and print their insurance values.

            IInsurable [] insurable =
                {standardShipment
            ,expressShipment
            ,internationalShipment
            };
           

            Console.WriteLine("\n\n==================================\ninsurance values by IInsurable[] array\n==================================\n");
            foreach (IInsurable item in insurable)
            {
                Console.WriteLine($"{((Shipment)item).GetType().Name} Insurance : {item.CaluclateInsurace()}");

            }

            //i make same logic Question h,i by deliveryReport class in one for loop
            Console.WriteLine("\n\n==================================\nQuestion h,i by deliveryReport class\n==================================\n");

            Console.WriteLine("tracking statuses\n");
            for (int i = 0; i < 6; i++)
            {
                if (i<3)
                {
                    
                    DeliveryReport.printShipment(trackables[i]);
                }
                

                if (i<3)
                {
                    if (i==2)
                        Console.WriteLine("\n\nInsurance\n");

                    continue;
                    
                    
                        
                    
                }
                DeliveryReport.printInsurance(insurable[i - 3]);

            }
            #endregion

        }
    }
}
