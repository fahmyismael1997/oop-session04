using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session04
{
    internal class DeliveryReport
    {
       public static void printShipment(ITrackable shipment)
        {
            Console.WriteLine($"Shipment {((Shipment)shipment).TrackingCode} is {shipment.GetTrackingStatus()}");
        }
       public static void printInsurance(IInsurable shipment)
        {
            Console.WriteLine($"{((Shipment)shipment).GetType().Name} Insurance : {shipment.CaluclateInsurace()}");
        }
    }
}
